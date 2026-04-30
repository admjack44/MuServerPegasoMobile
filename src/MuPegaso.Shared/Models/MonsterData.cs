namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Estructura de enemigo/monstruo compatible con Mu Monarch.
    /// </summary>
    public class MonsterData
    {
        public int MonsterId { get; set; }
        public string Name { get; set; } = "";
        public int Level { get; set; }
        public string Description { get; set; } = "";
        
        // Stats
        public int Hp { get; set; }
        public int CurrentHp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int MagicAttack { get; set; }
        public int MagicDefense { get; set; }
        
        // Resistencias
        public int FireResistance { get; set; }
        public int IceResistance { get; set; }
        public int LightningResistance { get; set; }
        
        // Recompensas
        public int ExpReward { get; set; }
        public int ZenReward { get; set; }
        public int DropRate { get; set; }               // Porcentaje 0-100
        public int QuestPointReward { get; set; }       // Puntos de quest
        
        // Propiedades especiales
        public bool IsElite { get; set; }               // Monstruo de élite
        public bool IsBoss { get; set; }                // Boss de área
        public bool IsRaidBoss { get; set; }            // Raid boss
        public int AttackRangeMs { get; set; }          // Rango de ataque
        public int VisionRangeMs { get; set; }          // Rango de visión
        public int CriticalResistance { get; set; }     // Resistencia a críticos
        
        // Comportamiento
        public int AggressiveLevel { get; set; }        // 0=Pasivo, 1=Normal, 2=Agresivo
        public bool CanFly { get; set; }
        public bool CanSwim { get; set; }
        
        /// <summary>
        /// Obtiene la dificultad relativa del monstruo.
        /// </summary>
        public int GetDifficulty()
        {
            int difficulty = 1;
            if (IsElite) difficulty += 1;
            if (IsBoss) difficulty += 2;
            if (IsRaidBoss) difficulty += 5;
            return difficulty;
        }
    }
}