using EFT;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Injection;

namespace HardcoreRules.Models
{
    public class SecureContainerRestrictionError : InventoryError
    {
        private readonly Item _item = null!;

        // Required for classes that are added to IL2CPP
        public SecureContainerRestrictionError(IntPtr pointer) : base(pointer)
        {

        }

        public SecureContainerRestrictionError(Item item) : base(ClassInjector.DerivedConstructorPointer<SecureContainerRestrictionError>())
        {
            ClassInjector.DerivedConstructorBody(this);
            ClassInjector.InvokeBaseConstructor<InventoryError>(this);

            _item = item;
        }

        public override string ToString()
        {
            return $"Cannot place {_item?.LocalizedName()} into your secure container per Hardcore Rules";
        }

        public override string GetLocalizedDescription() => ToString();
    }
}
