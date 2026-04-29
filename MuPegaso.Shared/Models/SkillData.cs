using System.Collections.Generic;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Estructura de habilidad/skill compatible con Mu Monarch.
    /// </summary>
    public class SkillData
    {
        public int SkillId { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public CharacterClass RequiredClass { get; set; }
        public int RequiredLevel { get; set; }
        public int CurrentLevel { get; set; }
        public int MaxLevel { get; set; }
        
        // Costos
        public int ManaCost { get; set; }
        public int CooldownMs { get; set; }      // Cooldown en milisegundos
        
        // Efectos de daño
        public double DamageMultiplier { get; set; }
        public int FlatDamageBonus { get; set; }
        
        // Area de efecto
        public bool IsAOE { get; set; }
        public int AOERadius { get; set; }       // En pixels
        
        // Control temporal
        public bool IsChanneled { get; set; }    // Requiere canalización
        public int ChannelDurationMs { get; set; }
        
        // Tipo de skill
        public SkillType Type { get; set; }
        public SkillTarget Target { get; set; }
        
        /// <summary>
        /// Obtiene si el skill requiere target específico.
        /// </summary>
        public bool RequiresTarget => Target == SkillTarget.Single || Target == SkillTarget.Multiple;
    }

    /// <summary>
    /// Tipo de habilidad.
    /// </summary>
    public enum SkillType : byte
    {
        Physical = 0,    // Daño físico
        Magic = 1,       // Daño mágico
        Hybrid = 2,      // Daño físico + mágico
        Heal = 3,        // Curación
        Buff = 4,        // Buff/soporte
        Debuff = 5,      // Debuff/maldición
        Summon = 6,      // Invocación
        Utility = 7      // Utilidad (teleport, etc)
    }

    /// <summary>
    /// Target del skill.
    /// </summary>
    public enum SkillTarget : byte
    {
        Self = 0,        // Se aplica a uno mismo
        Single = 1,      // Un target
        Multiple = 2,    // Múltiples targets (AOE)
        Party = 3,       // Todo el party
        AOE = 4          // Area amplia
    }
}