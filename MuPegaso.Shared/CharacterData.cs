namespace MuPegaso.Shared
{
    public class CharacterData
    {
        // Identidad básica
        public string Name { get; set; } = "";
        public int Level { get; set; }
        public long Experience { get; set; }

        // Stats Clásicos
        public int Strength { get; set; }
        public int Agility { get; set; }
        public int Vitality { get; set; }
        public int Energy { get; set; }

        // Ubicación
        public int MapId { get; set; }
        public int PosX { get; set; }
        public int PosY { get; set; }

        // ECONOMÍA Y VIP (Lo que pediste)
        public long Zen { get; set; }
        public int Diamonds { get; set; }      // Moneda de pago/recargas
        public int BoundDiamonds { get; set; } // Diamantes ligados (eventos)
        public int VipLevel { get; set; }      // 0 = Normal, 1-15 = VIP
        public DateTime VipExpiration { get; set; }

        // Configuración
        public string Language { get; set; } = "es"; // "es", "en", "pt"
    }
}