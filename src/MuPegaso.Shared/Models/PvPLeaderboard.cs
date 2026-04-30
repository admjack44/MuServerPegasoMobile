using System;
using System.Collections.Generic;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Entrada en el leaderboard global de PvP.
    /// </summary>
    public class PvPLeaderboardEntry
    {
        public int Rank { get; set; }
        public int CharacterId { get; set; }
        public string CharacterName { get; set; } = "";
        public CharacterClass Class { get; set; }
        public int Level { get; set; }
        public int CombatPower { get; set; }
        public int GuildId { get; set; }
        public string GuildName { get; set; } = "";
        public int ServerId { get; set; }
        public string ServerName { get; set; } = "";
        
        // PvP Stats Globales
        public int TotalWins { get; set; }
        public int TotalLosses { get; set; }
        public int TotalMatches => TotalWins + TotalLosses;
        public double WinRate => TotalMatches > 0 ? (TotalWins * 100.0) / TotalMatches : 0;
        
        // Combat Stats
        public int TotalKills { get; set; }
        public int TotalDeaths { get; set; }
        public int TotalAssists { get; set; }
        public double KDA => TotalDeaths > 0 
            ? (TotalKills + (TotalAssists * 0.5)) / (double)TotalDeaths 
            : TotalKills + (TotalAssists * 0.5);
        
        public long TotalDamageDealt { get; set; }
        public long TotalDamageTaken { get; set; }
        public long TotalHealingDone { get; set; }
        
        // Recompensas
        public long TotalZenEarned { get; set; }
        public int TotalDiamondsEarned { get; set; }
        
        // Logros especiales
        public int FirstBloodAchievements { get; set; }
        public int PentakillAchievements { get; set; }
        public int UndefeatedMatches { get; set; }
        
        // Temporada
        public int SeasonPoints { get; set; }
        public int PreviousSeasonPoints { get; set; }
        public DateTime LastUpdated { get; set; }
        public DateTime LastMatchTime { get; set; }
        
        /// <summary>
        /// Obtiene el rating general basado en múltiples factores.
        /// </summary>
        public int GetOverallRating()
        {
            double winRateScore = WinRate * 0.4;           // 40% de win rate
            double kdaScore = System.Math.Min(KDA * 10, 40); // Max 40% por KDA
            double seasonsScore = System.Math.Min(SeasonPoints / 50, 20); // Max 20%
            
            return (int)(winRateScore + kdaScore + seasonsScore);
        }
        
        /// <summary>
        /// Obtiene el título/rango basado en leaderboard position.
        /// </summary>
        public string GetTitle()
        {
            return Rank switch
            {
                <= 1 => "👑 Leyenda Viva",
                <= 10 => "⭐ Leyenda",
                <= 50 => "✦ Maestro",
                <= 100 => "✧ Élite",
                <= 200 => "⚔ Veterano",
                <= 500 => "🗡 Guerrero",
                _ => "⚡ Luchador"
            };
        }
        
        /// <summary>
        /// Obtiene el color/rango visual.
        /// </summary>
        public LeaderboardTier GetTier()
        {
            return Rank switch
            {
                <= 10 => LeaderboardTier.Legend,
                <= 50 => LeaderboardTier.Master,
                <= 100 => LeaderboardTier.Elite,
                <= 200 => LeaderboardTier.Veteran,
                <= 500 => LeaderboardTier.Warrior,
                _ => LeaderboardTier.Fighter
            };
        }
        
        /// <summary>
        /// Obtiene el promedio de daño por match.
        /// </summary>
        public long GetAverageDamagePerMatch()
        {
            return TotalMatches > 0 ? TotalDamageDealt / TotalMatches : 0;
        }
        
        /// <summary>
        /// Obtiene el progreso a siguiente rango en puntos.
        /// </summary>
        public (int current, int next, int progress) GetSeasonProgress()
        {
            int nextThreshold = ((Rank / 10) + 1) * 1000;
            int currentThreshold = (Rank / 10) * 1000;
            int progress = SeasonPoints - currentThreshold;
            int needed = nextThreshold - currentThreshold;
            
            return (currentThreshold, nextThreshold, progress);
        }
    }

    /// <summary>
    /// Estadísticas agregadas de temporada.
    /// </summary>
    public class PvPSeasonStats
    {
        public int SeasonNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<PvPLeaderboardEntry> FinalRankings { get; set; } = new();
        
        public long TotalMatches { get; set; }
        public long TotalDamageDone { get; set; }
        public int TotalDeaths { get; set; }
        public int TotalKills { get; set; }
        
        public PvPLeaderboardEntry SeasonChampion { get; set; } = new();
        public List<PvPLeaderboardEntry> RewardedPlayers { get; set; } = new();
    }

    /// <summary>
    /// Rango/Tier de leaderboard.
    /// </summary>
    public enum LeaderboardTier : byte
    {
        Fighter = 0,
        Warrior = 1,
        Veteran = 2,
        Elite = 3,
        Master = 4,
        Legend = 5
    }
}