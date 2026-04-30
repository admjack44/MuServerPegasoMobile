namespace MuPegaso.Shared.Network
{
    public sealed class C2SEquipItem
    {
        public int CharacterId { get; set; }
        public int InventorySlot { get; set; }
        public int EquipmentSlot { get; set; }
        public int? RequestId { get; set; }
    }

    public sealed class S2CEquipItemResult
    {
        public bool Success { get; set; }
        public int ErrorCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public int AppliedSkillId { get; set; }
        public int? RequestId { get; set; }
        public List<InventoryDeltaEntry> InventoryDelta { get; set; } = new();
        public List<StatDeltaEntry> StatsDelta { get; set; } = new();
    }

    public sealed class InventoryDeltaEntry
    {
        public byte Scope { get; set; } // 0=Inventory, 1=Equipment
        public int Slot { get; set; }
        public int ItemId { get; set; }
    }

    public sealed class StatDeltaEntry
    {
        public string Stat { get; set; } = string.Empty;
        public long Value { get; set; }
    }
}
