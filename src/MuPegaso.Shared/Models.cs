namespace MuPegaso.Shared
{
    public enum CharacterClass : byte 
    { 
        DarkWizard = 0,      // DW ✓
        DarkKnight = 16,     // DK ✓
        FairyElf = 32,       // Elf ✓
        MagicGladiator = 48, // MG
        DarkLord = 64,       // DL ✓
        Slayer = 80,         // SL
        Summoner = 96,       // SM
        RageFighter = 112,   // RG
        IllusionKnight = 128 // IK
    }

    public class CharacterData
    {
        public string Name { get; set; } = "";
        public CharacterClass Class { get; set; }
        public int Level { get; set; }
        public int MasterLevel { get; set; }

        // Stats Base
        public int Str { get; set; }
        public int Agi { get; set; }
        public int Vit { get; set; }
        public int Ene { get; set; }
        public int Cmd { get; set; } // Comando DL

        // Economía Estilo Monarch/Immortal
        public long Zen { get; set; }             // Moneda básica
        public int BoundDiamonds { get; set; }    // Diamantes de eventos
        public int UnboundDiamonds { get; set; }  // Diamantes de recarga (Trade)

        // Progreso
        public int VipLevel { get; set; }
        public int CombatPower { get; set; }      // El famoso CP
        public int AttackSpeed { get; set; } = 50;

        // Ubicación
        public short PosX { get; set; }
        public short PosY { get; set; }
        public int MapId { get; set; }

        /// <summary>Campos adicionales para persistencia Dapper / DataServer.</summary>
        public long Experience { get; set; }
        public string Inventory { get; set; } = "";
    }
}