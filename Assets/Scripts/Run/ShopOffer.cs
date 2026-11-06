using UnityEngine;

namespace DungeonSlash
{
    /// <summary>A stable slot in one merchant's stock, backed by the authored item or perk.</summary>
    public sealed class ShopOffer
    {
        public EquipmentData Item { get; }
        public PerkData Perk { get; }
        public ShopOffer(EquipmentData item, float priceMultiplier = 1) { Item = item; Price = Mathf.Max(0, Mathf.RoundToInt((item != null ? item.price : 0) * priceMultiplier)); }
        public ShopOffer(PerkData perk, float priceMultiplier = 1) { Perk = perk; Price = Mathf.Max(0, Mathf.RoundToInt((perk != null ? perk.shopPrice : 0) * priceMultiplier)); }
        public string DisplayName => Perk != null ? Perk.displayName : Item != null ? Item.displayName : string.Empty;
        public string Description => Perk != null ? Perk.description : Item != null ? Item.description : string.Empty;
        public Sprite Icon => Perk != null ? Perk.icon : Item != null ? Item.icon : null;
        public int Price { get; }
        public bool Purchased { get; internal set; }
    }
}
