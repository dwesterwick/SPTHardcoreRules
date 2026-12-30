using BepInEx;
using BepInEx.Unity.IL2CPP;
using HardcoreRules.Helpers;
using HardcoreRules.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HardcoreRules
{
    [BepInPlugin(ModInfo.GUID, ModInfo.MODNAME, ModInfo.MOD_VERSION)]
    [BepInDependency("com.sptushonka.core")]
    public class HardcoreRulesPugin : BasePlugin
    {
        public override void Load()
        {
            Log.LogInfo("Loading HardcoreRulesPlugin...");

            LoggingUtil.Instance = new LoggingUtil(Log);

            if (ConfigUtil.UsingHardcoreProfile)
            {
                enablePatches();
            }
            else
            {
                LoggingUtil.Instance.LogWarning("Loading HardcoreRulesPlugin...not using a hardcore profile");
            }

            LoggingUtil.Instance.LogInfo("Loading HardcoreRulesPlugin...done.");
        }

        private void enablePatches()
        {
            new Patches.MenuShowPatch().Enable();

            if (!ConfigUtil.CurrentConfig.IsModEnabled())
            {
                LoggingUtil.Instance.LogWarning("Loading HardcoreRulesPlugin...using a hardcore profile but mod is disabled");
                return;
            }

            LoggingUtil.Instance.LogInfo("Loading HardcoreRulesPlugin...enabling patches...");

            if (ConfigUtil.CurrentConfig.Services.DisableScavRaids)
            {
                new Patches.SideSelectionUpdatePatch().Enable();
            }

            if (ConfigUtil.CurrentConfig.Services.DisableInsurance)
            {
                new Patches.InsuranceScreenPatch().Enable();
                new Patches.DisableInsuranceForItemClassPatch().Enable();
                new Patches.RemoveInsureOptionPatch().Enable();
            }

            if (ConfigUtil.CurrentConfig.Services.DisableTraderRepairs)
            {
                new Patches.RemoveRepairOptionPatch().Enable();
            }

            if (ConfigUtil.CurrentConfig.Services.DisablePostRaidHealing)
            {
                new Patches.HealthTreatmentScreenShowPatch().Enable();
                new Patches.HealthTreatmentScreenAddTreatmentPatch().Enable();
            }

            if (ConfigUtil.CurrentConfig.SecureContainer.UseModWhitelists)
            {
                new Patches.ItemCheckActionPatch().Enable();
                new Patches.GetPrioritizedContainersForLootPatch().Enable();
            }
        }
    }
}
