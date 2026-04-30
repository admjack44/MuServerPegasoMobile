using System;
using System.Collections.Generic;
using System.Linq;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Sistema de cola de matchmaking para eventos PvP.
    /// Encuentra y balancea automáticamente equipos 3v3.
    /// </summary>
    public class MatchmakingQueue
    {
        public int QueueId { get; set; }
        public string QueueName { get; set; } = "";
        public PvPEventType EventType { get; set; }
        public MatchmakingStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // Jugadores en cola
        public List<QueuedPlayer> QueuedPlayers { get; set; } = new();
        public int EstimatedWaitSeconds { get; set; } = 60;
        
        // Criterios de búsqueda
        public int MinLevel { get; set; }
        public int MaxLevel { get; set; }
        public int MinCombatPower { get; set; }
        public int MaxCombatPower { get; set; }
        
        // Límites de balanceo
        public int MaxCPDifference { get; set; } = 2000;
        public int MaxLevelDifference { get; set; } = 10;
        public int MaxGearDifference { get; set; } = 500;
        
        // Stats
        public int SuccessfulMatches { get; set; }
        public int FailedMatches { get; set; }
        public double AverageMatchTime { get; set; }
        
        public int PlayerCount => QueuedPlayers.Count;
        
        /// <summary>
        /// Obtiene si hay suficientes jugadores para crear match.
        /// </summary>
        public bool CanCreateMatch => PlayerCount >= 6;
        
        /// <summary>
        /// Obtiene el tiempo de espera estimado en segundos.
        /// </summary>
        public int GetEstimatedWaitTime()
        {
            // Fórmula: ajustar estimación según jugadores en cola
            if (PlayerCount < 3) return 120;
            if (PlayerCount < 6) return 60;
            if (PlayerCount >= 12) return 15;
            return 30;
        }
        
        /// <summary>
        /// Añade un jugador a la cola.
        /// </summary>
        public bool EnqueuePlayer(QueuedPlayer player)
        {
            // Validar criterios
            if (player.Level < MinLevel || player.Level > MaxLevel)
                return false;
            if (player.CombatPower < MinCombatPower || player.CombatPower > MaxCombatPower)
                return false;
            
            // Evitar duplicados
            if (QueuedPlayers.Any(p => p.CharacterId == player.CharacterId))
                return false;
            
            player.QueuedAt = DateTime.UtcNow;
            QueuedPlayers.Add(player);
            
            // Actualizar tiempo estimado
            EstimatedWaitSeconds = GetEstimatedWaitTime();
            
            return true;
        }
        
        /// <summary>
        /// Remueve un jugador de la cola.
        /// </summary>
        public bool DequeuePlayer(int characterId)
        {
            var player = QueuedPlayers.FirstOrDefault(p => p.CharacterId == characterId);
            if (player == null) return false;
            
            QueuedPlayers.Remove(player);
            EstimatedWaitSeconds = GetEstimatedWaitTime();
            return true;
        }
        
        /// <summary>
        /// Obtiene jugadores que coincidan con criterios de búsqueda.
        /// </summary>
        public List<QueuedPlayer> GetEligiblePlayers(QueuedPlayer referencePlayer)
        {
            return QueuedPlayers.Where(p =>
                p.CharacterId != referencePlayer.CharacterId &&
                System.Math.Abs(p.Level - referencePlayer.Level) <= MaxLevelDifference &&
                System.Math.Abs(p.CombatPower - referencePlayer.CombatPower) <= MaxCPDifference
            ).ToList();
        }
        
        /// <summary>
        /// Obtiene el jugador más antiguo en la cola.
        /// </summary>
        public QueuedPlayer? GetOldestPlayer()
        {
            return QueuedPlayers.OrderBy(p => p.QueuedAt).FirstOrDefault();
        }
        
        /// <summary>
        /// Limpia jugadores inactivos (más de 10 minutos en cola).
        /// </summary>
        public int ClearInactivePlayers(int inactiveMinutes = 10)
        {
            var cutoffTime = DateTime.UtcNow.AddMinutes(-inactiveMinutes);
            var inactivePlayers = QueuedPlayers.Where(p => p.QueuedAt < cutoffTime).ToList();
            
            foreach (var player in inactivePlayers)
                QueuedPlayers.Remove(player);
            
            return inactivePlayers.Count;
        }
    }

    /// <summary>
    /// Jugador en cola de matchmaking.
    /// </summary>
    public class QueuedPlayer
    {
        public int CharacterId { get; set; }
        public string CharacterName { get; set; } = "";
        public CharacterClass Class { get; set; }
        public int Level { get; set; }
        public int CombatPower { get; set; }
        public int ServerId { get; set; }
        public int GuildId { get; set; }
        public string GuildName { get; set; } = "";
        public DateTime QueuedAt { get; set; }
        
        // Preferencias
        public string PreferredLanguage { get; set; } = "es";
        public bool WantsCrossServer { get; set; } = true;
        
        // Stats
        public int WinRate { get; set; }     // Porcentaje
        public int TotalMatches { get; set; }
        
        /// <summary>
        /// Obtiene el tiempo en cola (en segundos).
        /// </summary>
        public int GetQueueTime()
        {
            return (int)(DateTime.UtcNow - QueuedAt).TotalSeconds;
        }
        
        /// <summary>
        /// Obtiene si el jugador ha estado esperando mucho tiempo.
        /// </summary>
        public bool HasWaitedLong(int maxSeconds = 300)
        {
            return GetQueueTime() > maxSeconds;
        }
    }

    /// <summary>
    /// Estado de la cola de matchmaking.
    /// </summary>
    public enum MatchmakingStatus : byte
    {
        Waiting = 0,        // Esperando jugadores
        Matching = 1,       // Buscando equipos balanceados
        MatchFound = 2,     // Match encontrado
        Creating = 3,       // Creando instancia del evento
        Cancelled = 4       // Cancelado
    }
}