using System.Reflection;
using EFT;
using HardcoreRules.Utils;
using SPTushonka.Reflection.Patching;

namespace HardcoreRules.Patches
{
    internal class InsuranceScreenPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(MatchmakerOperation).GetMethod(nameof(MatchmakerOperation.ShowMatchmakerInsuranceScreen), BindingFlags.Public | BindingFlags.Instance)!;
        }

        [PatchPrefix]
        protected static bool PatchPrefix(MatchmakerOperation __instance)
        {
            LoggingUtil.Instance.LogInfo("Skipping insurance screen...");

            __instance.ShowMatchmakerAcceptScreen();
            return false;
        }
    }
}
