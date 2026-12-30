using EFT.Communications;
using EFT.UI;
using HardcoreRules.Helpers;
using HardcoreRules.Utils;
using SPTushonka.Common.Http;
using SPTushonka.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HardcoreRules.Patches
{
    internal class MenuShowPatch : ModulePatch
    {
        private static bool _displayedProfileWarning = false;

        protected override MethodBase GetTargetMethod()
        {
            return typeof(MenuScreen).GetMethods().First(m => m.Name == nameof(MenuScreen.Show) && m.GetParameters().Length > 1);
        }

        [PatchPostfix]
        protected static void PatchPostfix()
        {
            if (!_displayedProfileWarning && !ConfigUtil.CurrentConfig.IsModEnabled() && ConfigUtil.UsingHardcoreProfile)
            {
                string profileWarningMessage = "Using a hardcore profile but Hardcore Rules is disabled";

                NotificationManager.DisplayWarningNotification(profileWarningMessage, EFT.Communications.ENotificationDurationType.Long);
                ServerLog.Log(ModInfo.MODNAME, profileWarningMessage, ServerLog.Warning);

                _displayedProfileWarning = true;
            }
        }
    }
}
