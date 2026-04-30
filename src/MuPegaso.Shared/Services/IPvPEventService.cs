using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MuPegaso.Shared.Services
{
    /// <summary>
    /// Interfaz para servicio de eventos PvP.
    /// Implementar en servidor central de eventos.
    /// </summary>
    public interface IPvPEventService
    {
        #region Event Management

        /// <summary>
        /// Crea un nuevo evento PvP.
        /// </summary>
        Task<Result<PvPEventData>> CreateEventAsync(PvPEventData eventData);
        
        /// <summary>
        /// Obtiene un evento específico.
        /// </summary>
        Task<Result<PvPEventData>> GetEventAsync(int eventId);
        
        /// <summary>
        /// Obtiene todos los eventos activos.
        /// </summary>
        Task<Result<List<PvPEventData>>> GetActiveEventsAsync();
        
        /// <summary>
        /// Obtiene eventos según su estado.
        /// </summary>
        Task<Result<List<PvPEventData>>> GetEventsByStatusAsync(PvPEventStatus status);
        
        /// <summary>
        /// Inicia un evento.
        /// </summary>
        Task<Result<bool>> StartEventAsync(int eventId);
        
        /// <summary>
        /// Finaliza un evento.
        /// </summary>
        Task<Result<bool>> EndEventAsync(int eventId, int winningTeamId);
        
        /// <summary>
        /// Cancela un evento.
        /// </summary>
        Task<Result<bool>> CancelEventAsync(int eventId, string reason);

        #endregion

        #region Team Management

        /// <summary>
        /// Añade un jugador a un evento.
        /// </summary>
        Task<Result<bool>> JoinEventAsync(int eventId, int characterId, int serverId);
        
        /// <summary>
        /// Remueve un jugador de un evento.
        /// </summary>
        Task<Result<bool>> LeaveEventAsync(int eventId, int characterId);
        
        /// <summary>
        /// Obtiene un equipo específico.
        /// </summary>
        Task<Result<PvPTeam>> GetTeamAsync(int eventId, int teamId);
        
        /// <summary>
        /// Obtiene todos los equipos de un evento.
        /// </summary>
        Task<Result<List<PvPTeam>>> GetTeamsAsync(int eventId);

        #endregion

        #region Matchmaking

        /// <summary>
        /// Crea una cola de matchmaking.
        /// </summary>
        Task<Result<MatchmakingQueue>> CreateQueueAsync(PvPEventType eventType, int minLevel, int maxLevel);
        
        /// <summary>
        /// Obtiene una cola específica.
        /// </summary>
        Task<Result<MatchmakingQueue>> GetQueueAsync(int queueId);
        
        /// <summary>
        /// Añade un jugador a la cola.
        /// </summary>
        Task<Result<bool>> EnqueuePlayerAsync(int queueId, QueuedPlayer player);
        
        /// <summary>
        /// Remueve un jugador de la cola.
        /// </summary>
        Task<Result<bool>> DequeuePlayerAsync(int queueId, int characterId);
        
        /// <summary>
        /// Busca un match para los jugadores en cola.
        /// </summary>
        Task<Result<PvPEventData>> FindMatchAsync(int queueId);

        #endregion

        #region Cross-Server Communication

        /// <summary>
        /// Envía un mensaje entre servidores.
        /// </summary>
        Task<Result<bool>> SendCrossServerMessageAsync(CrossServerMessage message);
        
        /// <summary>
        /// Obtiene mensajes para un servidor.
        /// </summary>
        Task<Result<List<CrossServerMessage>>> GetCrossServerMessagesAsync(int serverId);
        
        /// <summary>
        /// Marca un mensaje como entregado.
        /// </summary>
        Task<Result<bool>> AcknowledgeMessageAsync(int messageId);

        #endregion

        #region Player Stats & Leaderboard

        /// <summary>
        /// Actualiza las estadísticas de un jugador después de un match.
        /// </summary>
        Task<Result<PvPLeaderboardEntry>> UpdatePlayerStatsAsync(int characterId, PvPParticipant stats);
        
        /// <summary>
        /// Obtiene el ranking del leaderboard.
        /// </summary>
        Task<Result<List<PvPLeaderboardEntry>>> GetLeaderboardAsync(int limit = 100);
        
        /// <summary>
        /// Obtiene el ranking por servidor.
        /// </summary>
        Task<Result<List<PvPLeaderboardEntry>>> GetServerLeaderboardAsync(int serverId, int limit = 50);
        
        /// <summary>
        /// Obtiene la entrada de un jugador en el leaderboard.
        /// </summary>
        Task<Result<PvPLeaderboardEntry>> GetPlayerLeaderboardEntryAsync(int characterId);
        
        /// <summary>
        /// Obtiene el top 10.
        /// </summary>
        Task<Result<List<PvPLeaderboardEntry>>> GetTopPlayersAsync(int count = 10);

        #endregion

        #region Logging & Analytics

        /// <summary>
        /// Guarda el log de un evento.
        /// </summary>
        Task<Result<bool>> SaveEventLogAsync(PvPEventLog log);
        
        /// <summary>
        /// Obtiene el log de un evento.
        /// </summary>
        Task<Result<PvPEventLog>> GetEventLogAsync(int eventId);

        #endregion

        #region Health & Monitoring

        /// <summary>
        /// Verifica la salud del servicio.
        /// </summary>
        Task<Result<ServiceHealthStatus>> GetHealthStatusAsync();

        #endregion
    }

    /// <summary>
    /// Respuesta genérica de operación.
    /// </summary>
    public class Result<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; } = default!;
        public string Message { get; set; } = "";
        public int ErrorCode { get; set; }
        
        public Result() { }
        
        public Result(bool success, T data, string message = "")
        {
            Success = success;
            Data = data;
            Message = message;
        }
        
        public Result(bool success, string message, int errorCode = 0)
        {
            Success = success;
            Message = message;
            ErrorCode = errorCode;
        }
        
        public static Result<T> SuccessResult(T data, string message = "Operación exitosa") =>
            new(true, data, message);
        
        public static Result<T> ErrorResult(string message, int errorCode = 1) =>
            new(false, message, errorCode);
    }

    /// <summary>
    /// Estado de salud del servicio.
    /// </summary>
    public class ServiceHealthStatus
    {
        public bool IsHealthy { get; set; }
        public int ActiveEvents { get; set; }
        public int ActiveQueues { get; set; }
        public int PlayersInQueues { get; set; }
        public double AverageMatchDuration { get; set; }
        public int SuccessfulMatches { get; set; }
        public int FailedMatches { get; set; }
        public DateTime LastCheck { get; set; }
    }
}