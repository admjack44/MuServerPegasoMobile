using System;
using System.Collections.Generic;
using System.Linq;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Sistema de eventos PvP 3v3 Cross-Server.
    /// Compatible con Mu Monarch. Estructura principal del evento.
    /// </summary>
    public class PvPEventData
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = "";
        public string EventDescription { get; set; } = "";
        public PvPEventType EventType { get; set; }
        public PvPEventStatus Status { get; set; }
        
        // Temporalización
        public DateTime CreatedAt { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime ScheduledTime { get; set; }
        public int DurationSeconds { get; set; }
        
        // Teams
        public PvPTeam TeamAlpha { get; set; } = new();
        public PvPTeam TeamBeta { get; set; } = new();
        
        // Configuración
        public int MinLevel { get; set; } = 1;
        public int MaxLevel { get; set; } = 400;
        public int MinCombatPower { get; set; } = 0;
        public int MaxCombatPower { get; set; } = int.MaxValue;
        public int MaxPlayersPerTeam { get; set; } = 3;
        
        // Ubicación del evento
        public int ArenaMapId { get; set; }
        public string ArenaName { get; set; } = "";
        public short ArenaStartX { get; set; }
        public short ArenaStartY { get; set; }
        public int ArenaRadius { get; set; } = 200;  // Área permitida en pixels
        
        // Recompensas
        public long ZenPrizeBase { get; set; }
        public long ZenPrizeWin { get; set; }
        public int DiamondPrizeBase { get; set; }
        public int DiamondPrizeWin { get; set; }
        public int ExperiencePrizeBase { get; set; }
        public int ExperiencePrizeWin { get; set; }
        
        // Stats
        public int TotalParticipants { get; set; }
        public int WinningTeamId { get; set; } = -1;  // 0=Alpha, 1=Beta, -1=No decidido
        public long TotalDamageDone { get; set; }
        
        // Configuración especial
        public bool HasPvPProtection { get; set; } = true;
        public bool AllowSpectators { get; set; } = true;
        public bool IsCrossServer { get; set; } = true;
        
        /// <summary>
        /// Obtiene si el evento acepta registros.
        /// </summary>
        public bool IsRegistrationOpen => Status == PvPEventStatus.Recruiting && !IsExpired;
        
        /// <summary>
        /// Obtiene si el evento está activo.
        /// </summary>
        public bool IsActive => Status == PvPEventStatus.InProgress;
        
        /// <summary>
        /// Obtiene si el evento ha expirado.
        /// </summary>
        public bool IsExpired => EndTime < DateTime.UtcNow;
        
        /// <summary>
        /// Obtiene si ambos teams están listos para iniciar.
        /// </summary>
        public bool BothTeamsReady => TeamAlpha.IsFull && TeamBeta.IsFull && Status == PvPEventStatus.WaitingToStart;
        
        /// <summary>
        /// Obtiene el equipo ganador.
        /// </summary>
        public PvPTeam? GetWinningTeam()
        {
            return WinningTeamId == 0 ? TeamAlpha : WinningTeamId == 1 ? TeamBeta : null;
        }
        
        /// <summary>
        /// Obtiene el tiempo restante en segundos.
        /// </summary>
        public int GetTimeRemainingSeconds()
        {
            int remaining = (int)(EndTime - DateTime.UtcNow).TotalSeconds;
            return remaining > 0 ? remaining : 0;
        }
        
        /// <summary>
        /// Obtiene el progreso del evento en porcentaje.
        /// </summary>
        public double GetProgressPercent()
        {
            if (Status != PvPEventStatus.InProgress) return 0;
            
            double total = (EndTime - StartTime).TotalSeconds;
            double elapsed = (DateTime.UtcNow - StartTime).TotalSeconds;
            
            return (elapsed / total) * 100;
        }
    }

    /// <summary>
    /// Equipo en evento PvP 3v3.
    /// </summary>
    public class PvPTeam
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = "";
        public int LeaderId { get; set; }
        public string LeaderName { get; set; } = "";
        public int LeaderGuildId { get; set; }
        public string LeaderGuildName { get; set; } = "";
        
        public List<PvPParticipant> Members { get; set; } = new();
        
        // Stats acumulados
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public long DamageDealt { get; set; }
        public long DamageTaken { get; set; }
        public long TotalHealing { get; set; }
        
        // Estado
        public DateTime CreatedAt { get; set; }
        public bool IsReady { get; set; }
        
        public int MaxMembers => 3;
        public bool IsFull => Members.Count >= MaxMembers;
        public int MemberCount => Members.Count;
        
        /// <summary>
        /// Obtiene el KDA promedio del equipo.
        /// </summary>
        public double GetAverageKDA()
        {
            if (Members.Count == 0) return 0;
            double totalKDA = Members.Sum(m => m.GetKDA());
            return totalKDA / Members.Count;
        }
        
        /// <summary>
        /// Obtiene el CP promedio del equipo.
        /// </summary>
        public int GetAverageCombatPower()
        {
            if (Members.Count == 0) return 0;
            return (int)(Members.Sum(m => m.CombatPower) / (double)Members.Count);
        }
        
        /// <summary>
        /// Obtiene el nivel promedio del equipo.
        /// </summary>
        public int GetAverageLevel()
        {
            if (Members.Count == 0) return 0;
            return (int)(Members.Average(m => m.Level));
        }
        
        /// <summary>
        /// Añade un participante al equipo.
        /// </summary>
        public bool AddParticipant(PvPParticipant participant)
        {
            if (IsFull || Members.Any(m => m.CharacterId == participant.CharacterId))
                return false;
            
            Members.Add(participant);
            return true;
        }
        
        /// <summary>
        /// Remueve un participante del equipo.
        /// </summary>
        public bool RemoveParticipant(int characterId)
        {
            var participant = Members.FirstOrDefault(m => m.CharacterId == characterId);
            if (participant == null) return false;
            
            Members.Remove(participant);
            
            // Si el líder se fue, asignar nuevo
            if (LeaderId == characterId && Members.Count > 0)
            {
                LeaderId = Members[0].CharacterId;
                LeaderName = Members[0].CharacterName;
            }
            
            return true;
        }
        
        /// <summary>
        /// Obtiene un miembro por ID.
        /// </summary>
        public PvPParticipant? GetMember(int characterId) =>
            Members.FirstOrDefault(m => m.CharacterId == characterId);
        
        /// <summary>
        /// Obtiene todos los miembros vivos.
        /// </summary>
        public List<PvPParticipant> GetAliveMembers() =>
            Members.Where(m => m.IsAlive).ToList();
    }

    /// <summary>
    /// Participante individual en evento PvP 3v3.
    /// </summary>
    public class PvPParticipant
    {
        public int CharacterId { get; set; }
        public string CharacterName { get; set; } = "";
        public CharacterClass Class { get; set; }
        public int Level { get; set; }
        public int CombatPower { get; set; }
        public int GuildId { get; set; }
        public string GuildName { get; set; } = "";
        public int ServerId { get; set; }
        
        // Stats en tiempo real del evento
        public int CurrentHp { get; set; }
        public int MaxHp { get; set; }
        public int CurrentMana { get; set; }
        public int MaxMana { get; set; }
        
        // Combat Stats
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public long DamageDealt { get; set; }
        public long DamageTaken { get; set; }
        public long HealingDone { get; set; }
        public long HealingTaken { get; set; }
        
        // Logros
        public int SkillsUsed { get; set; }
        public int BuffsApplied { get; set; }
        
        // Estado
        public bool IsAlive { get; set; } = true;
        public DateTime LastActionTime { get; set; }
        public DateTime JoinedAt { get; set; }
        
        // Posición
        public short PosX { get; set; }
        public short PosY { get; set; }
        
        /// <summary>
        /// Obtiene el KDA (Kills/Deaths/Assists).
        /// </summary>
        public double GetKDA()
        {
            if (Deaths == 0) return Kills + Assists;
            return (Kills + (Assists * 0.5)) / (double)Deaths;
        }
        
        /// <summary>
        /// Obtiene el daño promedio por acción.
        /// </summary>
        public long GetAverageDamage()
        {
            if (SkillsUsed == 0) return 0;
            return DamageDealt / SkillsUsed;
        }
        
        /// <summary>
        /// Obtiene el porcentaje de daño del total del equipo.
        /// </summary>
        public double GetDamageSharePercent(long teamTotalDamage)
        {
            if (teamTotalDamage == 0) return 0;
            return (DamageDealt * 100.0) / teamTotalDamage;
        }
        
        /// <summary>
        /// Obtiene el rating de contribución (0-100).
        /// </summary>
        public int GetContributionRating()
        {
            double kda = GetKDA();
            double damageScore = (DamageDealt / 100000.0) * 30; // Max 30 points
            double survivalScore = (IsAlive ? 10 : 0);
            double assistScore = Assists * 5;
            
            double total = (kda * 20) + damageScore + survivalScore + assistScore;
            return (int)System.Math.Min(total, 100);
        }
        
        /// <summary>
        /// Aplica daño al participante.
        /// </summary>
        public int TakeDamage(int damage)
        {
            int actualDamage = System.Math.Min(damage, CurrentHp);
            CurrentHp -= actualDamage;
            DamageTaken += actualDamage;
            
            if (CurrentHp <= 0)
            {
                CurrentHp = 0;
                IsAlive = false;
            }
            
            return actualDamage;
        }
        
        /// <summary>
        /// Aplica curación al participante.
        /// </summary>
        public int Heal(int amount)
        {
            int actualHealing = System.Math.Min(amount, MaxHp - CurrentHp);
            CurrentHp += actualHealing;
            HealingTaken += actualHealing;
            return actualHealing;
        }
    }

    /// <summary>
    /// Tipo de evento PvP.
    /// </summary>
    public enum PvPEventType : byte
    {
        TeamDeathMatch = 0,      // 3v3 - Último equipo en pie
        CaptureTheFlag = 1,      // 3v3 - Capturar la bandera
        DominationMode = 2,      // 3v3 - Control de puntos
        SurvivalMode = 3,        // 3v3 - Olas de enemigos
        TournamentBracket = 4,   // Torneo de eliminación
        RoyaleBattle = 5         // Battle royale 3v3
    }

    /// <summary>
    /// Estado del evento PvP.
    /// </summary>
    public enum PvPEventStatus : byte
    {
        Recruiting = 0,          // Aceptando registros
        WaitingToStart = 1,      // Esperando hora de inicio
        PreMatch = 2,            // Warmup (30 segundos)
        InProgress = 3,          // En progreso
        Ended = 4,               // Finalizado
        Cancelled = 5,           // Cancelado
        Archived = 6             // Archivado
    }
}