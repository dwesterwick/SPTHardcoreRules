using System.Reflection;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.Reflection.Patching;

namespace HardcoreRules.Patches
{
    // The game's own copy of InsuranceCompany.ItemTypeAvailableForInsurance in this method can't be patched
    internal class RemoveInsureOptionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(ItemContextInteractionsSwitcher).GetMethod(nameof(ItemContextInteractionsSwitcher.IsInteractive), BindingFlags.Public | BindingFlags.Instance)!;
        }

        [PatchPostfix]
        protected static void PatchPostfix(ref IResult __result, EItemInfoButton button)
        {
            if ((button == EItemInfoButton.Insure) && __result.Succeed)
            {
                __result = new FailedResult("Insurance is disabled per Hardcore Rules");
            }
        }
    }
}
