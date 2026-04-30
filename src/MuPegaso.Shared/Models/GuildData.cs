using System;
using System.Collections.Generic;
using System.Linq;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Estructura de gremio/clan compatible con Mu Monarch.
    /// </summary>
    public class GuildData
    {
        public int GuildId { get; set; }
        public string GuildName { get; set; } = "";
        public string GuildMaster { get; set; } = "";
        public string GuildLogo { get; set; } = "";      // URL o ID del logo
        public DateTime CreatedAt { get; set; }
        public string Notice { get; set; } = "";
        public string Description { get; set; } = "";
        
        public List<GuildMember> Members { get; set; } = new();
        public int Level { get; set; } = 1;
        public int Experience { get; set; }
        public long Treasury { get; set; }               // Zen del gremio
        public int MaxMembers { get; set; } = 100;
        
        // Propiedades
        public bool HasCastle { get; set; }
        public int CastleMapId { get; set; }
        public long AllianceWarScore { get; set; }
        
        /// <summary>
        /// Obtiene si el gremio está lleno.
        /// </summary>
        public bool IsFull => Members.Count >= MaxMembers;
        
        /// <summary>
        /// Obtiene el número de miembros activos.
        /// </summary>
        public int GetActiveMemberCount() => Members.Count(m => m.IsOnline);
        
        /// <summary>
        /// Busca un miembro por nombre.
        /// </summary>
        public GuildMember? FindMember(string characterName) => 
            Members.FirstOrDefault(m => m.CharacterName == characterName);
        
        /// <summary>
        /// Busca un miembro por ID.
        /// </summary>
        public GuildMember? FindMemberById(int characterId) => 
            Members.FirstOrDefault(m => m.CharacterId == characterId);
    }

    /// <summary>
    /// Miembro de un gremio.
    /// </summary>
    public class GuildMember
    {
        public int CharacterId { get; set; }
        public string CharacterName { get; set; } = "";
        public CharacterClass Class { get; set; }
        public int Level { get; set; }
        public GuildPosition Position { get; set; }
        public DateTime JoinedAt { get; set; }
        public int Contribution { get; set; }           // Contribución acumulada
        public long DepositedZen { get; set; }
        public bool IsOnline { get; set; }
    }

    /// <summary>
    /// Posición en el gremio.
    /// </summary>
    public enum GuildPosition : byte
    {
        Member = 0,         // Miembro normal
        Officer = 1,        // Oficial (puede invitar/echar)
        SubMaster = 2,      // Submaestro (puede gestionar gremio)
        Master = 3          // Maestro (control total)
    }
}