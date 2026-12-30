using HardcoreRules.Helpers;
using HardcoreRules.Routers;
using HardcoreRules.Routers.Internal;
using HardcoreRules.Server.Internal;
using HardcoreRules.Services;
using HardcoreRules.Utils;
using HardcoreRules.Utils.OfferSourceUtils;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Generators.Ragfair;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables.Globals;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services.Commerce;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Services.Ragfair;
using SPTarkov.Server.Core.Utils;

namespace HardcoreRules.Server;

internal class ToggleHardcoreRulesTests
{
    private CountingLogger _logger = null!;
    private MockConfigUtil _configUtil = null!;
    private ToggleHardcoreRulesService _toggleService = null!;
    private ToggleHardcoreRulesRouter _router = null!;
    private MongoId _hardcoreSession;
    private MongoId _standardSession;

    [OneTimeSetUp]
    public void Setup()
    {
        RunFromSptInstallDirectoryService.RunFromSptInstallDirectory(() => DI.GetInstance());

        _logger = new CountingLogger();
        _configUtil = new MockConfigUtil(Get<ModHelper>());
        _configUtil.CurrentConfig.Debug.Enabled = true;

        LoggingUtil logging = new LoggingUtil(_logger, _configUtil);
        OfferModificationUtil offers = new OfferModificationUtil(logging, _configUtil, Get<TradersTable>(), Get<TemplateTable>(), Get<ItemHelper>());
        MockTranslationService translations = new MockTranslationService(logging, _configUtil, Get<LocaleTable>(), Get<LocaleService>(), Get<ServerLocalisationService>());

        _toggleService = new ToggleHardcoreRulesService
        (
            logging,
            _configUtil,
            Get<RagfairConfig>(),
            new TraderOffersUtil(logging, _configUtil, Get<TradersTable>(), translations, offers),
            new GiftOffersUtil(logging, Get<GiftsConfig>()),
            new FenceOffersUtil(logging, Get<FenceService>(), Get<TraderConfig>()),
            new FleaMarketOffersUtil(logging, _configUtil, Get<RagfairConfig>(), Get<GlobalTable>(), Get<TradersTable>(), offers,
                Get<RagfairOfferGenerator>(), Get<RagfairOfferService>(), Get<RagfairController>())
        );
        _toggleService.OnLoadAsync(CancellationToken.None).Wait();

        _router = new ToggleHardcoreRulesRouter(logging, _configUtil, Get<JsonUtil>(), new ProfileUtil(Get<ProfileHelper>()), _toggleService);

        _hardcoreSession = CreateProfile(AddHardcoreProfileService.HARDCORE_PROFILE_NAME);
        _standardSession = CreateProfile("Standard");
    }

    [TearDown]
    public void TearDown()
    {
        _configUtil.CurrentConfig.UseForAllProfiles = new MockConfigUtil(Get<ModHelper>()).CurrentConfig.UseForAllProfiles;
        _toggleService.ToggleHardcoreRules(false);
        _logger.Reset();
    }

    [Test]
    public void RulesApplyToEveryProfileByDefault()
    {
        Assert.IsTrue(new MockConfigUtil(Get<ModHelper>()).CurrentConfig.UseForAllProfiles);
    }

    [Test]
    public void OtherProfileCannotTurnRulesOff()
    {
        Assert.AreEqual("true", Connect(_hardcoreSession));
        Assert.IsTrue(ToggleHardcoreRulesService.HardcoreRulesEnabled);

        Assert.AreEqual("true", Connect(_standardSession));
        Assert.IsTrue(ToggleHardcoreRulesService.HardcoreRulesEnabled, "A non-hardcore profile turned the rules off");
    }

    [Test]
    public void ProfileEditionDecidesWhenSettingIsOff()
    {
        _configUtil.CurrentConfig.UseForAllProfiles = false;

        Assert.AreEqual("true", Connect(_hardcoreSession));
        Assert.IsTrue(ToggleHardcoreRulesService.HardcoreRulesEnabled);

        Assert.AreEqual("false", Connect(_standardSession));
        Assert.IsFalse(ToggleHardcoreRulesService.HardcoreRulesEnabled);
    }

    [Test]
    public void SimultaneousConnectionsEnableRulesOnce()
    {
        using Barrier barrier = new Barrier(6);
        Thread[] threads = Enumerable.Range(0, 6).Select(_ => new Thread(() =>
        {
            barrier.SignalAndWait();
            _toggleService.ToggleHardcoreRules(true);
        })).ToArray();

        foreach (Thread thread in threads) thread.Start();
        foreach (Thread thread in threads) thread.Join();

        Assert.AreEqual(1, _logger.Count("Enabling hardcore rules...done."));
    }

    [Test]
    public void DisabledFleaMarketAllowsNoOffersForAnyEdition()
    {
        List<RagFairActiveOfferCount> limits = Get<GlobalTable>().Configuration.RagFair.MaxActiveOfferCount;
        Assert.IsTrue(limits.Any(limit => limit.CountForSpecialEditions > 0));

        Connect(_hardcoreSession);

        limits = Get<GlobalTable>().Configuration.RagFair.MaxActiveOfferCount;
        Assert.IsTrue(limits.All(limit => limit.Count == 0), "Standard editions can list offers");
        Assert.IsTrue(limits.All(limit => limit.CountForSpecialEditions == 0), "Special editions can list offers");
    }

    private static T Get<T>() where T : notnull => DI.GetInstance().GetService<T>();

    private string? Connect(MongoId sessionId)
    {
        RequestData request = new RequestData("", new EmptyRequestData(), sessionId, null, CancellationToken.None);
        return _router.HandleRoute(SharedRouterHelpers.GetRoutePath("ToggleHardcoreRules"), request).AsTask().Result;
    }

    private static MongoId CreateProfile(string edition)
    {
        MongoId sessionId = new MongoId();
        Get<SaveServer>().CreateProfile(new SPTarkov.Server.Core.Models.Eft.Profile.Info { ProfileId = sessionId, Username = edition, Edition = edition });

        return sessionId;
    }

    private class CountingLogger : MockLogger<HardcoreRules_Server>, SPTarkov.Common.Models.Logging.ISptLogger<HardcoreRules_Server>
    {
        private readonly System.Collections.Concurrent.ConcurrentQueue<string> _messages = new();

        public int Count(string text) => _messages.Count(message => message.EndsWith(text));
        public void Reset() => _messages.Clear();

        void SPTarkov.Common.Models.Logging.ISptLogger<HardcoreRules_Server>.Info(string data, Exception? ex) => _messages.Enqueue(data);
    }
}
