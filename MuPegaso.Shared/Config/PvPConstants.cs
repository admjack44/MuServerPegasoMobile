namespace MuPegaso.Shared.Config
{
    /// <summary>
    /// Constantes y configuración de sistema PvP 3v3 cross-server.
    /// </summary>
    public static class PvPConstants
    {
        #region Match Configuration

        public const int TeamSize = 3;
        public const int TotalPlayersPerMatch = 6;
        public const int MinPlayersToStartMatch = 6;
        
        #endregion

        #region Timing (en segundos)

        public const int MatchDurationSeconds = 600;            // 10 minutos
        public const int PreMatchWarmupSeconds = 30;
        public const int RespawnDelaySeconds = 15;
        public const int MatchStartCountdownSeconds = 10;
        public const int BuffDurationSeconds = 60;
        public const int CooldownBetweenMatches = 10;
        
        #endregion

        #region Event Scheduling

        public const int EventCheckIntervalSeconds = 30;        // Revisar eventos cada 30s
        public const int EventRegistrationCloseSeconds = 60;    // Cierra 1 min antes
        public const int MaxQueueWaitSeconds = 600;             // 10 min máximo en cola
        
        #endregion

        #region Scoring - Team Deathmatch

        public const int KillPointsBase = 100;
        public const int AssistPointsBase = 50;
        public const int DamagePointsMultiplier = 1;            // 1 punto por daño
        public const int SurvivalBonusPoints = 50;
        public const int FirstBloodBonusPoints = 200;
        
        #endregion

        #region Rewards

        // Recompensas base (por participación)
        public const long ZenRewardBase = 100000;               // 100k Zen
        public const int DiamondRewardBase = 100;
        public const int ExperienceRewardBase = 50000;
        
        // Bonus por victoria
        public const long ZenWinBonus = 200000;                 // 200k Zen adicionales
        public const int DiamondWinBonus = 250;
        public const int ExperienceWinBonus = 100000;
        
        // Bonus especiales
        public const int TopDamageDealerBonus = 50000;           // Zen
        public const int MostKillsBonus = 75000;
        public const int BestSurvivalBonus = 40000;
        
        #endregion

        #region Restrictions & Protection

        public const int MinimumLevelForPvP = 1;
        public const int MinimumCPForPvP = 0;
        
        // Protección para nuevos jugadores
        public const int ProtectedLevelThreshold = 10;
        
        // Requisitos mínimos
        public const int MinRequiredMatches = 5;                // Mínimo de matches antes de leaderboard
        
        #endregion

        #region Balance & Matchmaking

        public const int MaxCPDifferencePerTeam = 2000;
        public const int MaxLevelDifferencePerTeam = 10;
        public const int MaxGearDifferencePerTeam = 500;
        
        // Tolerance increases over time
        public const int ToleranceIncreasePerMinute = 100;      // +100 CP tolerance por minuto
        
        #endregion

        #region Cross-Server

        public const int MaxCrossServerLatencyMs = 500;         // 500ms máximo
        public const int CrossServerMessageTimeoutMs = 3000;    // 3 segundos timeout
        public const int MaxMessageRetries = 3;
        
        #endregion

        #region Events Schedule (UTC)

        public const string DailyEventTime = "20:00";           // 8 PM
        public const string WeekendEventTime = "14:00";         // 2 PM sábado/domingo
        public const int EventsPerDay = 6;                      // 6 eventos diarios
        
        #endregion

        #region Leaderboard

        public const int LeaderboardMaxEntries = 100;
        public const int SeasonDurationDays = 30;
        public const int MinMatchesForLeaderboard = 10;
        
        #endregion

        #region Arena Configuration

        public const int ArenaMinWidth = 200;
        public const int ArenaMinHeight = 200;
        public const int ArenaDefaultRadius = 200;
        
        #endregion

        #region Performance & Limits

        public const int MaxEventsPerServer = 10;
        public const int MaxQueuesActive = 5;
        public const int MaxPlayersInQueue = 1000;
        public const int MessageBufferSize = 10000;
        
        #endregion

        #region Debug Flags

#if DEBUG
        public const bool EnableDebugLogging = true;
        public const bool EnableTestMode = true;
        public const int TestMatchDurationSeconds = 60;         // 1 minuto en test
#else
        public const bool EnableDebugLogging = false;
        public const bool EnableTestMode = false;
        public const int TestMatchDurationSeconds = 600;
#endif

        #endregion
    }
}