using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using EFT.UI.Insurance;
using SPTushonka.Reflection.Patching;

namespace HardcoreRules.Patches
{
    internal class DisableInsuranceForItemClassPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(InsuranceCompany).GetMethod(
                nameof(InsuranceCompany.ItemTypeAvailableForInsurance),
                BindingFlags.Public | BindingFlags.Instance,
                null,
                new Type[] { typeof(InsuredItem) },
                null)!;
        }

        [PatchPrefix]
        protected static bool PatchPrefix(ref bool __result)
        {
            __result = false;
            return false;
        }
    }
}
