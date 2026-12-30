using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;
using HardcoreRules.Models;
using HardcoreRules.Utils;
using Il2CppInterop.Runtime.InteropTypes;

namespace HardcoreRules.Helpers
{
    public static class WhitelistHelpers
    {
        public static bool IsAllowedToBePlacedIn(this Item item, EFT.InventoryLogic.IContainer container)
        {
            if ((container == null) || (container.ParentItem == null))
            {
                throw new ArgumentNullException(nameof(container));
            }

            if (!ConfigUtil.CurrentConfig.SecureContainer.UseModWhitelists)
            {
                return true;
            }

            if (!container.ParentItem.IsOrIsInASecureContainer())
            {
                return true;
            }

            InventoryController? inventoryController = container.GetInventoryController();

            // A Fika host also handles the inventories of other players and bots, and their own game applies these rules
            if (CurrentRaidSettings.IsInRaid && !inventoryController.IsLocalPlayer())
            {
                return true;
            }

            if ((inventoryController != null) && item.AreAllContainedItemsWhitelisted(inventoryController))
            {
                return true;
            }

            return false;
        }

        public static InventoryController? GetInventoryController(this EFT.InventoryLogic.IContainer container)
        {
            InventoryController? inventoryController = (container.ParentItem.Owner as Il2CppObjectBase)?.TryCast<InventoryController>();
            if (inventoryController == null)
            {
                LoggingUtil.Instance.LogWarning("Could not retrieve InventoryController for " + container.ParentItem.LocalizedName());
            }

            return inventoryController;
        }

        private static bool IsLocalPlayer(this InventoryController? inventoryController)
        {
            InventoryController? localController = CurrentRaidSettings.LocalInventoryController;
            return (inventoryController != null) && (localController != null) && (inventoryController.Pointer == localController.Pointer);
        }

        public static bool IsExamined(this Item item, InventoryController inventoryController)
        {
            return inventoryController == null || inventoryController.Examined(item);
        }

        public static bool IsWhitelisted(this Item item, bool isExamined)
        {
            return item.IsWhitelisted(isExamined, CurrentRaidSettings.IsInRaid);
        }

        public static bool IsWhitelisted(this Item item, bool isExamined, bool inRaid)
        {
            if (IsItemInWhitelist(item, ConfigUtil.CurrentConfig.SecureContainer.Whitelists.Global))
            {
                return true;
            }

            if (inRaid)
            {
                if (!isExamined && IsItemInWhitelist(item, ConfigUtil.CurrentConfig.SecureContainer.Whitelists.InRaid.Uninspected))
                {
                    return true;
                }

                if (isExamined && IsItemInWhitelist(item, ConfigUtil.CurrentConfig.SecureContainer.Whitelists.InRaid.Inspected))
                {
                    return true;
                }
            }
            else
            {
                if (IsItemInWhitelist(item, ConfigUtil.CurrentConfig.SecureContainer.Whitelists.InHideout))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsItemInWhitelist(this Item item, string[] whitelist)
        {
            if (whitelist.Contains(item.TemplateId.ToString()))
            {
                return true;
            }

            foreach (string id in whitelist)
            {
                if (item.Template.IsChildOf(id))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool AreAllContainedItemsWhitelisted(this Item item, InventoryController inventoryController)
        {
            foreach (Item childItem in item.GetAllItems())
            {
                bool isContainedItemExamined = childItem.IsExamined(inventoryController);
                if (!childItem.IsWhitelisted(isContainedItemExamined))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
