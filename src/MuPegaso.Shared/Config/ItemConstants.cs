namespace MuPegaso.Shared.Config
{
    /// <summary>
    /// Constantes y configuración de items.
    /// </summary>
    public static class ItemConstants
    {
        #region Inventory

        public const int MaxInventorySlots = 12;        // 4x3 grid
        public const int MaxEquipSlots = 11;
        public const int MaxStorageSlots = 48;          // 8x6 warehouse
        
        #endregion

        #region Weapon Types

        public const byte ItemType_Sword = 0;
        public const byte ItemType_Axe = 1;
        public const byte ItemType_Mace = 2;
        public const byte ItemType_Spear = 3;
        public const byte ItemType_Staff = 4;
        public const byte ItemType_Wand = 5;
        public const byte ItemType_Bow = 6;
        public const byte ItemType_Crossbow = 7;
        public const byte ItemType_Claw = 8;
        public const byte ItemType_Katar = 9;
        
        #endregion

        #region Armor Types

        public const byte ItemType_Helmet = 10;
        public const byte ItemType_Armor = 11;
        public const byte ItemType_Pants = 12;
        public const byte ItemType_Gloves = 13;
        public const byte ItemType_Boots = 14;
        
        #endregion

        #region Accessories

        public const byte ItemType_Ring = 15;
        public const byte ItemType_Necklace = 16;
        public const byte ItemType_Bracelet = 17;
        public const byte ItemType_Earring = 18;
        
        #endregion

        #region Consumables & Materials

        public const byte ItemType_Potion = 20;
        public const byte ItemType_Material = 21;
        public const byte ItemType_Ingredient = 22;
        public const byte ItemType_QuestItem = 23;
        public const byte ItemType_Scroll = 24;
        public const byte ItemType_Gem = 25;
        
        #endregion

        #region Rarity Levels

        public const byte Rarity_Common = 0;
        public const byte Rarity_Uncommon = 1;
        public const byte Rarity_Rare = 2;
        public const byte Rarity_Epic = 3;
        public const byte Rarity_Legendary = 4;
        public const byte Rarity_Mythic = 5;
        
        #endregion

        #region Enhancement

        public const int MaxEnhancementLevel = 15;
        public const int MaxOptionsLevel = 4;
        public const int MaxSocketCount = 3;
        
        #endregion
    }
}