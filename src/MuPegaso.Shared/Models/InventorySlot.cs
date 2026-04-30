namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Ranura de inventario con item opcional.
    /// </summary>
    public class InventorySlot
    {
        public int SlotIndex { get; set; }
        public ItemData? Item { get; set; }
        public int Quantity { get; set; } = 1; // Para items apilables (pociones, materiales)
        
        public bool IsEmpty => Item == null || Item.Id == 0;
        
        /// <summary>
        /// Obtiene el ID del item o 0 si está vacío.
        /// </summary>
        public int GetItemId() => Item?.Id ?? 0;
        
        /// <summary>
        /// Limpia la ranura.
        /// </summary>
        public void Clear()
        {
            Item = null;
            Quantity = 0;
        }
    }
}