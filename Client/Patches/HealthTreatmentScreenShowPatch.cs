using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using EFT.UI;
using SPTushonka.Reflection.Patching;
using TMPro;

namespace HardcoreRules.Patches
{
    internal class HealthTreatmentScreenShowPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(HealthTreatmentServiceView).GetMethod(nameof(HealthTreatmentServiceView.Show), BindingFlags.Public | BindingFlags.Instance)!;
        }

        [PatchPostfix]
        protected static void PatchPostfix(HealthTreatmentServiceView __instance)
        {
            __instance._applyButton.GameObject.SetActive(false);
            __instance._selectAllToggle.gameObject.SetActive(false);

            __instance._quickHealNote.SetText("Post-raid healing disabled per Hardcore Rules");

            __instance._costTotalField.fontSize = __instance._cashInStashField.fontSize;
            __instance._costTotalField.SetText("N/A");
        }
    }
}
