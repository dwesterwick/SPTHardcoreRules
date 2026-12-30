using HardcoreRules.Server.Internal;
using HardcoreRules.Services;
using HardcoreRules.Utils;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;

namespace HardcoreRules.Server;

internal class HardcoreProfileTests
{
    private const string RECORDER_ID = "6526909b539ee574cb624991";

    private TemplateTable _templateTable = null!;

    [OneTimeSetUp]
    public void Setup()
    {
        RunFromSptInstallDirectoryService.RunFromSptInstallDirectory(() => DI.GetInstance());

        _templateTable = DI.GetInstance().GetService<TemplateTable>();
        _templateTable.Profiles.Remove(AddHardcoreProfileService.HARDCORE_PROFILE_NAME);

        MockConfigUtil configUtil = new MockConfigUtil(DI.GetInstance().GetService<ModHelper>());
        LoggingUtil loggingUtil = new LoggingUtil(new MockLogger<HardcoreRules_Server>(), configUtil);
        MockTranslationService translationService = new MockTranslationService
        (
            loggingUtil,
            configUtil,
            DI.GetInstance().GetService<LocaleTable>(),
            DI.GetInstance().GetService<LocaleService>(),
            DI.GetInstance().GetService<ServerLocalisationService>()
        );

        new AddHardcoreProfileService(loggingUtil, configUtil, _templateTable, translationService)
            .OnLoadAsync(CancellationToken.None).Wait();
    }

    [Test]
    public void StarterProfileHasNoKnife()
    {
        foreach (List<Item> items in GetStarterItems())
        {
            Assert.IsFalse(items.Any(item => item.SlotId == "Scabbard"), "Starter profile still has a knife");
        }
    }

    [Test]
    public void StarterProfileKeepsRecorder()
    {
        foreach (List<Item> items in GetStarterItems())
        {
            Assert.IsTrue(items.Any(item => item.Template == RECORDER_ID), "Starter profile lost its recorder");
        }
    }

    private IEnumerable<List<Item>> GetStarterItems()
    {
        ProfileSides profile = _templateTable.Profiles[AddHardcoreProfileService.HARDCORE_PROFILE_NAME];

        return [profile.Bear!.Character!.Inventory!.Items!, profile.Usec!.Character!.Inventory!.Items!];
    }
}
