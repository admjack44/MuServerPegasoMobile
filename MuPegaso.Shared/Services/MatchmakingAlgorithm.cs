using System;
using System.Collections.Generic;
using System.Linq;

namespace MuPegaso.Shared.Services
{
    /// <summary>
    /// Algoritmo de matchmaking balanceado para 3v3 PvP.
    /// Considera múltiples factores para crear equipos justos.
    /// </summary>
    public static class MatchmakingAlgorithm
    {
        /// <summary>
        /// Busca y crea un match balanceado desde jugadores en cola.
        /// </summary>
        public static MatchResult FindBestMatch(List<QueuedPlayer> queuedPlayers, int tolerance = 2000)
        {
            if (queuedPlayers.Count < 6)
                return new MatchResult { Success = false, Message = "No hay suficientes jugadores" };

            try
            {
                // Ordenar por CP para mejorar búsqueda
                var sortedPlayers = queuedPlayers.OrderBy(p => p.CombatPower).ToList();

                // Intentar encontrar 6 jugadores balanceados
                var selectedPlayers = FindBalancedTeamPlayers(sortedPlayers, tolerance);

                if (selectedPlayers.Count < 6)
                    return new MatchResult { Success = false, Message = "No se encontró balance adecuado" };

                // Dividir en teams
                var (team1, team2) = DivideIntoTeams(selectedPlayers);

                // Validar balance
                if (!IsBalanced(team1, team2, tolerance))
                    return new MatchResult { Success = false, Message = "Teams no están balanceados" };

                return new MatchResult
                {
                    Success = true,
                    Team1 = team1,
                    Team2 = team2,
                    BalanceScore = CalculateBalanceScore(team1, team2)
                };
            }
            catch (Exception ex)
            {
                return new MatchResult { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        /// <summary>
        /// Encuentra 6 jugadores balanceados de la lista de cola.
        /// </summary>
        private static List<QueuedPlayer> FindBalancedTeamPlayers(List<QueuedPlayer> players, int tolerance)
        {
            // Estrategia: seleccionar 3 pares balanceados
            var selected = new List<QueuedPlayer>();
            var remaining = new List<QueuedPlayer>(players);

            for (int i = 0; i < 3 && remaining.Count > 0; i++)
            {
                var player1 = remaining[0];
                remaining.RemoveAt(0);

                // Buscar un buen match para este jugador
                var player2 = remaining.FirstOrDefault(p =>
                    System.Math.Abs(p.CombatPower - player1.CombatPower) <= tolerance &&
                    System.Math.Abs(p.Level - player1.Level) <= 10
                );

                if (player2 != null)
                {
                    selected.Add(player1);
                    selected.Add(player2);
                    remaining.Remove(player2);
                }
            }

            return selected.Count >= 6 ? selected.Take(6).ToList() : selected;
        }

        /// <summary>
        /// Divide jugadores en dos teams balanceados.
        /// </summary>
        private static (List<QueuedPlayer> team1, List<QueuedPlayer> team2) DivideIntoTeams(
            List<QueuedPlayer> players)
        {
            // Estrategia: alternancia por CP para balance
            var sorted = players.OrderByDescending(p => p.CombatPower).ToList();
            var team1 = new List<QueuedPlayer>();
            var team2 = new List<QueuedPlayer>();

            for (int i = 0; i < sorted.Count; i++)
            {
                if (i % 2 == 0)
                    team1.Add(sorted[i]);
                else
                    team2.Add(sorted[i]);
            }

            return (team1, team2);
        }

        /// <summary>
        /// Valida si dos teams están balanceados.
        /// </summary>
        private static bool IsBalanced(List<QueuedPlayer> team1, List<QueuedPlayer> team2, int tolerance)
        {
            var avgCP1 = team1.Average(p => p.CombatPower);
            var avgCP2 = team2.Average(p => p.CombatPower);
            var avgLevel1 = team1.Average(p => p.Level);
            var avgLevel2 = team2.Average(p => p.Level);

            return System.Math.Abs(avgCP1 - avgCP2) <= tolerance &&
                   System.Math.Abs(avgLevel1 - avgLevel2) <= 5;
        }

        /// <summary>
        /// Calcula un score de balance (0-100, donde 100 es perfecto).
        /// </summary>
        private static double CalculateBalanceScore(List<QueuedPlayer> team1, List<QueuedPlayer> team2)
        {
            var avgCP1 = team1.Average(p => p.CombatPower);
            var avgCP2 = team2.Average(p => p.CombatPower);
            var cpDiff = System.Math.Abs(avgCP1 - avgCP2);

            // Máximo diferencia permitida para 100% score
            const int maxAllowedDiff = 500;

            if (cpDiff >= maxAllowedDiff * 2)
                return 0;

            return 100 - ((cpDiff / maxAllowedDiff) * 50);
        }

        /// <summary>
        /// Incrementa la tolerancia gradualmente si la cola es larga.
        /// </summary>
        public static int GetAdaptiveTolerance(int queuedPlayerCount, int baselineTolerance = 2000)
        {
            if (queuedPlayerCount < 3) return baselineTolerance;
            if (queuedPlayerCount < 6) return baselineTolerance + 500;
            if (queuedPlayerCount < 12) return baselineTolerance + 1000;
            return baselineTolerance + 1500;
        }
    }

    /// <summary>
    /// Resultado de una búsqueda de match.
    /// </summary>
    public class MatchResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public List<QueuedPlayer> Team1 { get; set; } = new();
        public List<QueuedPlayer> Team2 { get; set; } = new();
        public double BalanceScore { get; set; }  // 0-100
    }
}