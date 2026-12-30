using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using EFT.UI;
using EFT.UI.Matchmaker;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine;

namespace HardcoreRules.Patches
{
    internal class SideSelectionUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(MatchMakerSideSelectionScreen).GetMethod(nameof(MatchMakerSideSelectionScreen.Update), BindingFlags.Public | BindingFlags.Instance)!;
        }

        [PatchPostfix]
        protected static void PatchPostfix(MatchMakerSideSelectionScreen __instance)
        {
            __instance._savagesButton.GameObject.SetActive(false);
            __instance._savageModelView.GameObject.SetActive(false);
            __instance._savageBlockMessage.gameObject.SetActive(true);

            __instance._savageBlockMessage.SetText("Disabled Per Hardcore Rules");
            __instance._savageBlocker.alpha = 0.3f;
        }
    }
}
