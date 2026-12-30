using HardcoreRules.Utils;
using HardcoreRules.Utils.ModIntegrityTests;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;

namespace HardcoreRules;

[Injectable(TypePriority = OnLoadOrder.Preload + HardcoreRules_Server.LOAD_ORDER_OFFSET)]
public class HardcoreRules_Server : IOnLoad
{
    public const int LOAD_ORDER_OFFSET = 1;

    private ConfigUtil _configUtil;
    private ModIntegrityTestingUtil _modIntegrityTestingUtil;

    public HardcoreRules_Server(ConfigUtil configUtil, ModIntegrityTestingUtil modIntegrityTestingUtil)
    {
        _configUtil = configUtil;
        _modIntegrityTestingUtil = modIntegrityTestingUtil;
    }

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        RunModIntegrityCheck();

        return Task.CompletedTask;
    }

    private void RunModIntegrityCheck()
    {
        _modIntegrityTestingUtil.AddTest<ClientLibraryExistsTest>(_configUtil);

        if (_modIntegrityTestingUtil.RunAllTestsAndVerifyAllPassed())
        {
            return;
        }

        // Don't disable the mod: a dedicated Fika server doesn't have the client files
        _modIntegrityTestingUtil.LogAllFailureMessages();
    }
}
