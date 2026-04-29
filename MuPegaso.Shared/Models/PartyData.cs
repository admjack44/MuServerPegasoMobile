using System;
using System.Collections.Generic;
using System.Linq;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Estructura de party/grupo compatible con Mu Monarch.
    /// </summary>
    public class PartyData
    {
        public int PartyId { get; set; }
        public string PartyName { get; set; } = "";
        public int LeaderCharacterId { get; set; }
        public string LeaderName { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public List<PartyMember> Members { get; set; } = new();
        
        public int MaxMembers => 8;
        public bool IsFull => Members.Count >= MaxMembers;
        public int MemberCount => Members.Count;
        
        /// <summary>
        /// Obtiene si un miembro está en el party.
        /// </summary>
        public bool HasMember(int characterId) => Members.Any(m => m.CharacterId == characterId);
        
        /// <summary>
        /// Añade un miembro al party.
        /// </summary>
        public bool AddMember(PartyMember member)
        {
            if (IsFull || HasMember(member.CharacterId))
                return false;
            
            Members.Add(member);
            return true;
        }
        
        /// <summary>
        /// Remueve un miembro del party.
        /// </summary>
        public bool RemoveMember(int characterId)
        {
            var member = Members.FirstOrDefault(m => m.CharacterId == characterId);
            if (member == null) return false;
            
            Members.Remove(member);
            
            // Si el líder se fue, asignar nuevo líder
            if (LeaderCharacterId == characterId && Members.Count > 0)
                LeaderCharacterId = Members[0].CharacterId;
            
            return true;
        }
    }

    /// <summary>
    /// Miembro de un party.
    /// </summary>
    public class PartyMember
    {
        public int CharacterId { get; set; }
        public string CharacterName { get; set; } = "";
        public CharacterClass Class { get; set; }
        public int Level { get; set; }
        public int CurrentHp { get; set; }
        public int MaxHp { get; set; }
        public short PosX { get; set; }
        public short PosY { get; set; }
        public int MapId { get; set; }
        public bool IsOnline { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}