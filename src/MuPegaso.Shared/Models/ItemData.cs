namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Estructura de item/equipo compatible con Mu Monarch.
    /// </summary>
    public class ItemData
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public byte ItemType { get; set; }      // 0=Weapon, 1=Armor, 2=Accessory
        public byte ItemGroup { get; set; }     // Categoría específica
        public byte ItemIndex { get; set; }     // Índice dentro del grupo
        public byte Level { get; set; }         // Level del item
        public byte Durability { get; set; }    // 0-255 (255 = máxima)
        public byte CurrentDurability { get; set; }
        
        // Stats base
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int MagicAttack { get; set; }
        public int MagicDefense { get; set; }
        
        // Bonificaciones de atributos
        public int StrBonus { get; set; }
        public int AgiBonus { get; set; }
        public int VitBonus { get; set; }
        public int EneBonus { get; set; }
        
        // Propiedades especiales
        public int RequiredLevel { get; set; }
        public string RequiredClass { get; set; } = ""; // Clases que pueden equipar
        public bool IsBlessed { get; set; }             // Item bendecido (no desaparece)
        public bool IsAddedItem { get; set; }           // Tiene opciones adicionales
        public bool IsCursed { get; set; }              // Item maldito
        public bool IsLocked { get; set; }              // Protegido contra cambios
        
        // Económico
        public int Price { get; set; }                  // Precio en Zen
        public int SellPrice { get; set; }              // Precio de venta
        public int DiamondPrice { get; set; }           // Precio en diamantes
        
        /// <summary>
        /// Obtiene si el item está en buena condición.
        /// </summary>
        public bool IsInGoodCondition => CurrentDurability >= (Durability * 0.5);
        
        /// <summary>
        /// Obtiene el porcentaje de durabilidad restante.
        /// </summary>
        public double DurabilityPercent => Durability > 0 ? (CurrentDurability * 100.0) / Durability : 100.0;
    }
}