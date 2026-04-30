using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MuPegaso.Shared.Api
{
    /// <summary>
    /// Controlador de API para eventos PvP 3v3.
    /// Define todos los endpoints disponibles.
    /// </summary>
    public interface IPvPEventController
    {
        #region Event Endpoints

        /// <summary>
        /// GET /pvp/events
        /// Obtiene todos los eventos activos.
        /// </summary>
        Task<ApiResponse<List<PvPEventData>>> GetActiveEventsAsync();

        /// <summary>
        /// GET /pvp/events/{eventId}
        /// Obtiene un evento específico.
        /// </summary>
        Task<ApiResponse<PvPEventData>> GetEventAsync(int eventId);

        /// <summary>
        /// POST /pvp/events
        /// Crea un nuevo evento PvP.
        /// </summary>
        Task<ApiResponse<PvPEventData>> CreateEventAsync(CreateEventRequest request);

        /// <summary>
        /// PUT /pvp/events/{eventId}/start
        /// Inicia un evento.
        /// </summary>
        Task<ApiResponse<bool>> StartEventAsync(int eventId);

        /// <summary>
        /// PUT /pvp/events/{eventId}/end
        /// Finaliza un evento.
        /// </summary>
        Task<ApiResponse<bool>> EndEventAsync(int eventId, EndEventRequest request);

        /// <summary>
        /// DELETE /pvp/events/{eventId}
        /// Cancela un evento.
        /// </summary>
        Task<ApiResponse<bool>> CancelEventAsync(int eventId, string reason);

        #endregion

        #region Participation Endpoints

        /// <summary>
        /// POST /pvp/events/{eventId}/join
        /// Se une a un evento.
        /// </summary>
        Task<ApiResponse<bool>> JoinEventAsync(int eventId, JoinEventRequest request);

        /// <summary>
        /// POST /pvp/events/{eventId}/leave
        /// Sale de un evento.
        /// </summary>
        Task<ApiResponse<bool>> LeaveEventAsync(int eventId, int characterId);

        #endregion

        #region Matchmaking Endpoints

        /// <summary>
        /// POST /pvp/matchmaking/queue
        /// Se registra en cola de matchmaking.
        /// </summary>
        Task<ApiResponse<MatchmakingQueue>> EnqueueAsync(EnqueueRequest request);

        /// <summary>
        /// DELETE /pvp/matchmaking/queue/{queueId}
        /// Se retira de la cola.
        /// </summary>
        Task<ApiResponse<bool>> DequeueAsync(int queueId, int characterId);

        /// <summary>
        /// GET /pvp/matchmaking/queue/{queueId}/status
        /// Obtiene el estado de la cola.
        /// </summary>
        Task<ApiResponse<QueueStatusResponse>> GetQueueStatusAsync(int queueId);

        #endregion

        #region Leaderboard Endpoints

        /// <summary>
        /// GET /pvp/leaderboard
        /// Obtiene el leaderboard global.
        /// </summary>
        Task<ApiResponse<List<PvPLeaderboardEntry>>> GetLeaderboardAsync(int limit = 100);

        /// <summary>
        /// GET /pvp/leaderboard/server/{serverId}
        /// Obtiene el leaderboard por servidor.
        /// </summary>
        Task<ApiResponse<List<PvPLeaderboardEntry>>> GetServerLeaderboardAsync(int serverId, int limit = 50);

        /// <summary>
        /// GET /pvp/leaderboard/player/{characterId}
        /// Obtiene el ranking de un jugador.
        /// </summary>
        Task<ApiResponse<PvPLeaderboardEntry>> GetPlayerRankAsync(int characterId);

        #endregion

        #region Stats Endpoints

        /// <summary>
        /// GET /pvp/stats/player/{characterId}
        /// Obtiene estadísticas PvP de un jugador.
        /// </summary>
        Task<ApiResponse<PlayerPvPStats>> GetPlayerStatsAsync(int characterId);

        #endregion
    }

    #region Request/Response Models

    /// <summary>
    /// Request para crear evento.
    /// </summary>
    public class CreateEventRequest
    {
        public string EventName { get; set; } = string.Empty;
        public PvPEventType EventType { get; set; }
        public int MinLevel { get; set; }
        public int MaxLevel { get; set; }
        public int ArenaMapId { get; set; }
        public long ZenPrizeBase { get; set; }
        public int DiamondPrizeBase { get; set; }
    }

    /// <summary>
    /// Request para finalizar evento.
    /// </summary>
    public class EndEventRequest
    {
        public int WinningTeamId { get; set; }
    }

    /// <summary>
    /// Request para unirse a evento.
    /// </summary>
    public class JoinEventRequest
    {
        public int CharacterId { get; set; }
        public int ServerId { get; set; }
    }

    /// <summary>
    /// Request para entrar en queue.
    /// </summary>
    public class EnqueueRequest
    {
        public int CharacterId { get; set; }
        public string CharacterName { get; set; } = string.Empty;
        public CharacterClass Class { get; set; }
        public int Level { get; set; }
        public int CombatPower { get; set; }
        public int ServerId { get; set; }
        public int GuildId { get; set; }
        public PvPEventType PreferredEventType { get; set; }
    }

    /// <summary>
    /// Response del estado de cola.
    /// </summary>
    public class QueueStatusResponse
    {
        public int QueueId { get; set; }
        public int PlayerCount { get; set; }
        public int EstimatedWaitSeconds { get; set; }
        public MatchmakingStatus Status { get; set; }
    }

    /// <summary>
    /// Estadísticas PvP de jugador.
    /// </summary>
    public class PlayerPvPStats
    {
        public int CharacterId { get; set; }
        public string CharacterName { get; set; } = string.Empty;
        public int TotalMatches { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public double WinRate { get; set; }
        public int TotalKills { get; set; }
        public int TotalDeaths { get; set; }
        public double KDA { get; set; }
        public long TotalDamage { get; set; }
        public int LeaderboardRank { get; set; }
    }

    /// <summary>
    /// Respuesta genérica de API.
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; } = default!;
        public string Message { get; set; } = string.Empty;
        public int ErrorCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public ApiResponse() { }

        public ApiResponse(bool success, T data, string message = "")
        {
            Success = success;
            Data = data;
            Message = message;
        }

        public static ApiResponse<T> SuccessResponse(T data, string message = "Operación exitosa") =>
            new(true, data, message);

        public static ApiResponse<T> ErrorResponse(string message, int errorCode = 1) =>
            new(false, default!, message) { ErrorCode = errorCode };
    }

    #endregion
}