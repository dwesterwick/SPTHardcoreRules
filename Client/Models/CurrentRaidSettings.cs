using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

namespace HardcoreRules.Models
{
    public static class CurrentRaidSettings
    {
        // Fika patches AbstractGame.InRaid, so this also works for its raids
        public static bool IsInRaid => Singleton<AbstractGame>.Instantiated && Singleton<AbstractGame>.Instance.InRaid;

        public static bool IsScavRaid => IsInRaid && LocalPlayer?.Side == EPlayerSide.Savage;

        public static InventoryController? LocalInventoryController => LocalPlayer?.InventoryController;

        private static Player? LocalPlayer => Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null;
    }
}
