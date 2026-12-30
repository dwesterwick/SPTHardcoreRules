using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using EFT.InventoryLogic;
using HardcoreRules.Helpers;

namespace HardcoreRules.Patches
{
    internal class GetPrioritizedContainersForLootPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(InventoryEquipmentExtension).GetMethod(nameof(InventoryEquipmentExtension.GetPrioritizedContainersForLoot), BindingFlags.Public | BindingFlags.Static)!;
        }

        [PatchPostfix]
        protected static void PatchPostfix(ref Il2CppSystem.Collections.Generic.IEnumerable<EFT.InventoryLogic.IContainer> __result, Item item)
        {
            __result = __result.ToManagedList()
                .Where(container => item.IsAllowedToBePlacedIn(container))
                .ToIl2CppList()
                .Cast<Il2CppSystem.Collections.Generic.IEnumerable<EFT.InventoryLogic.IContainer>>();
        }
    }
}
