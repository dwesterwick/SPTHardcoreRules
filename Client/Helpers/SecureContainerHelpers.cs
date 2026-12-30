using EFT.InventoryLogic;

namespace HardcoreRules.Helpers
{
    public static class SecureContainerHelpers
    {
        public static bool IsSecureContainer(this Item item) => EFT.UI.DragAndDrop.ItemViewFactory.IsSecureContainer(item);

        public static bool IsOrIsInASecureContainer(this Item item)
        {
            foreach (Item parentItem in item.GetAllParentItemsAndSelf())
            {
                if (parentItem.IsSecureContainer())
                {
                    return true;
                }
            }

            return false;
        }
    }
}
