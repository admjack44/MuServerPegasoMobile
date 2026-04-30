using System;
using System.Collections.Generic;
using System.Linq;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Log detallado de un evento PvP para análisis y replay.
    /// </summary>
    public class PvPEventLog
    {
        public int LogId { get; set; }
        public int EventId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string EventName { get; set; } = "";
        
        public List<PvPEventAction> Actions { get; set; } = new();
        public List<PvPEventSnapshot> Snapshots { get; set; } = new();
        
        public int TotalActions => Actions.Count;
        public int TotalSnapshots => Snapshots.Count;
        
        /// <summary>
        /// Obtiene la duración del evento en segundos.
        /// </summary>
        public int GetDurationSeconds()
        {
            return (int)(EndTime - StartTime).TotalSeconds;
        }
        
        /// <summary>
        /// Añade una acción al log.
        /// </summary>
        public void AddAction(PvPEventAction action)
        {
            action.ActionId = Actions.Count + 1;
            Actions.Add(action);
        }
        
        /// <summary>
        /// Añade un snapshot al log.
        /// </summary>
        public void AddSnapshot(PvPEventSnapshot snapshot)
        {
            snapshot.SnapshotId = Snapshots.Count + 1;
            Snapshots.Add(snapshot);
        }
        
        /// <summary>
        /// Obtiene todas las acciones de un jugador específico.
        /// </summary>
        public List<PvPEventAction> GetPlayerActions(int characterId)
        {
            return Actions.Where(a => 
                a.SourceCharacterId == characterId || a.TargetCharacterId == characterId
            ).ToList();
        }
        
        /// <summary>
        /// Obtiene el daño total infligido en el evento.
        /// </summary>
        public long GetTotalDamage()
        {
            return Actions
                .Where(a => a.ActionType == PvPActionType.Damage)
                .Sum(a => a.Value);
        }
        
        /// <summary>
        /// Obtiene el número total de kills.
        /// </summary>
        public int GetTotalKills()
        {
            return Actions.Count(a => a.ActionType == PvPActionType.Death);
        }
    }

    /// <summary>
    /// Acción registrada en el evento.
    /// </summary>
    public class PvPEventAction
    {
        public int ActionId { get; set; }
        public DateTime Timestamp { get; set; }
        public int SourceCharacterId { get; set; }
        public string SourceCharacterName { get; set; } = "";
        public int TargetCharacterId { get; set; }
        public string TargetCharacterName { get; set; } = "";
        public PvPActionType ActionType { get; set; }
        public long Value { get; set; }                        // Daño, curación, etc.
        public string Details { get; set; } = "";              // Info adicional (skill usado, etc)
        
        public PvPEventAction() { }
        
        public PvPEventAction(int sourceId, int targetId, PvPActionType type, long value)
        {
            SourceCharacterId = sourceId;
            TargetCharacterId = targetId;
            ActionType = type;
            Value = value;
            Timestamp = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Snapshot del estado del evento en un punto temporal.
    /// </summary>
    public class PvPEventSnapshot
    {
        public int SnapshotId { get; set; }
        public DateTime Timestamp { get; set; }
        public List<ParticipantSnapshot> Participants { get; set; } = new();
        
        public int GetAlivePlayers()
        {
            return Participants.Count(p => p.IsAlive);
        }
    }

    /// <summary>
    /// Estado de un participante en un snapshot.
    /// </summary>
    public class ParticipantSnapshot
    {
        public int CharacterId { get; set; }
        public string CharacterName { get; set; } = "";
        public int CurrentHp { get; set; }
        public int MaxHp { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public long DamageDealt { get; set; }
        public long DamageTaken { get; set; }
        public bool IsAlive { get; set; }
        public short PosX { get; set; }
        public short PosY { get; set; }
    }

    /// <summary>
    /// Tipos de acciones en PvP.
    /// </summary>
    public enum PvPActionType : byte
    {
        Damage = 0,
        Heal = 1,
        BuffApplied = 2,
        BuffRemoved = 3,
        SkillUsed = 4,
        Death = 5,
        Revived = 6,
        PositionChanged = 7,
        CriticalHit = 8,
        Blocked = 9
    }
}