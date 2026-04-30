using System;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Estructura de buff/efecto temporal o permanente.
    /// </summary>
    public class BuffData
    {
        public int BuffId { get; set; }
        public string Name { get; set; } = "";
        public string IconName { get; set; } = "";
        public BuffType Type { get; set; }
        public long ExpirationTime { get; set; } // Unix timestamp o -1 para infinito
        
        // Bonificaciones de atributos
        public int StrBonus { get; set; }
        public int AgiBonus { get; set; }
        public int VitBonus { get; set; }
        public int EneBonus { get; set; }
        
        // Bonificaciones porcentuales
        public double DamageBonus { get; set; }      // En porcentaje 0.1 = 10%
        public double DefenseBonus { get; set; }     // En porcentaje
        public double CriticalBonus { get; set; }    // Bonificación de crítico
        public double EvasionBonus { get; set; }     // Bonificación de esquiva
        
        // Aplicación
        public int StackCount { get; set; } = 1;    // Cuántas veces está aplicado
        public bool IsStackable { get; set; }        // Puede apilarse
        
        /// <summary>
        /// Obtiene si el buff ha expirado.
        /// </summary>
        public bool IsExpired => ExpirationTime > 0 && ExpirationTime < DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        /// <summary>
        /// Obtiene el tiempo restante en segundos.
        /// </summary>
        public long GetRemainingSeconds()
        {
            if (ExpirationTime <= 0) return -1;
            long remaining = ExpirationTime - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return remaining > 0 ? remaining : 0;
        }
    }

    /// <summary>
    /// Tipo de buff/efecto.
    /// </summary>
    public enum BuffType : byte
    {
        Temporary = 0,   // Buff temporal (minutos/horas)
        Permanent = 1,   // Buff permanente (VIP, pass, etc.)
        Debuff = 2,      // Debuff/maldición
        Special = 3      // Buff especial (evento, temporada, etc.)
    }
}