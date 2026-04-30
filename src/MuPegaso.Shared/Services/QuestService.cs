using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MuPegaso.Shared.Models;

namespace MuPegaso.Shared.Services
{
    public interface IQuestService                                  
    {
        Task<List<QuestData>> GetAvailableQuestsAsync(int characterId, int level);
        Task<QuestData.PlayerProgress?> GetQuestProgressAsync(int characterId, int questId);
        Task<bool> StartQuestAsync(int characterId, int questId);
        Task<bool> UpdateQuestProgressAsync(int characterId, int questId, int progressDelta);
        Task<bool> CompleteQuestAsync(int characterId, int questId);
        Task<QuestRewardResult?> ClaimQuestRewardAsync(int characterId, int questId);
        Task<List<QuestData>> GetActiveQuestsAsync(int characterId);
        Task<Dictionary<int, QuestData.PlayerProgress>> GetAllQuestProgressAsync(int characterId);
    }

    public class QuestRewardResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public long RewardZen { get; set; }
        public int RewardExp { get; set; }
        public int RewardBoundDiamonds { get; set; }
        public List<ShopItemData> RewardItems { get; set; } = new();
    }

    /// <summary>
    /// Servicio central de gestión de misiones/quests.
    /// Maneja creación, progreso, completación y recompensas.
    /// </summary>
    public class QuestService : IQuestService
    {
        private readonly Dictionary<int, QuestData> _questDatabase;
        private readonly Dictionary<int, Dictionary<int, QuestData.PlayerProgress>> _playerQuestProgress;
        private readonly Dictionary<int, ShopItemData> _itemDatabase;
        private readonly object _progressLock = new object();

        public QuestService()
        {
            _questDatabase = new Dictionary<int, QuestData>();
            _playerQuestProgress = new Dictionary<int, Dictionary<int, QuestData.PlayerProgress>>();
            _itemDatabase = new Dictionary<int, ShopItemData>();
            InitializeDefaultQuests();
        }

        private void InitializeDefaultQuests()
        {
            // Main Story Quests
            _questDatabase[1] = new QuestData
            {
                QuestId = 1,
                Name = "The Beginning of Legend",
                Description = "Empieza tu viaje como un aventurero legendario",
                Type = QuestType.MainStory,
                RequiredLevel = 1,
                MinimumCombatPower = 100,
                TargetKills = 10,
                RewardZen = 1000,
                RewardExp = 500,
                RewardBoundDiamonds = 10,
                MaxCompletions = 1,
                CooldownHours = 0
            };

            _questDatabase[2] = new QuestData
            {
                QuestId = 2,
                Name = "Defeat the Dark Lord",
                Description = "Derrota al señor oscuro",
                Type = QuestType.MainStory,
                RequiredLevel = 20,
                MinimumCombatPower = 1000,
                TargetKills = 1,
                RewardZen = 10000,
                RewardExp = 5000,
                RewardBoundDiamonds = 50,
                MaxCompletions = 1,
                CooldownHours = 0
            };

            // Daily Quests
            _questDatabase[100] = new QuestData
            {
                QuestId = 100,
                Name = "Daily Hunting Quota",
                Description = "Caza 50 monstruos",
                Type = QuestType.DailyQuest,
                RequiredLevel = 1,
                MinimumCombatPower = 100,
                TargetKills = 50,
                RewardZen = 5000,
                RewardExp = 1000,
                RewardBoundDiamonds = 5,
                MaxCompletions = 1,
                CooldownHours = 24
            };

            _questDatabase[101] = new QuestData
            {
                QuestId = 101,
                Name = "Explore Dungeons",
                Description = "Completa 3 dungeons",
                Type = QuestType.DailyQuest,
                RequiredLevel = 10,
                MinimumCombatPower = 500,
                TargetDistance = 3,
                RewardZen = 7000,
                RewardExp = 2000,
                RewardBoundDiamonds = 8,
                MaxCompletions = 1,
                CooldownHours = 24
            };
        }

        public async Task<List<QuestData>> GetAvailableQuestsAsync(int characterId, int level)
        {
            return await Task.Run(() =>
            {
                return _questDatabase.Values
                    .Where(q => q.RequiredLevel <= level && !IsQuestBlocked(characterId, q.QuestId))
                    .ToList();
            });
        }

        public async Task<QuestData.PlayerProgress?> GetQuestProgressAsync(int characterId, int questId)
        {
            return await Task.Run(() =>
            {
                lock (_progressLock)
                {
                    if (_playerQuestProgress.TryGetValue(characterId, out var quests))
                    {
                        return quests.TryGetValue(questId, out var progress) ? progress : null;
                    }
                    return null;
                }
            });
        }

        public async Task<bool> StartQuestAsync(int characterId, int questId)
        {
            return await Task.Run(() =>
            {
                if (!_questDatabase.ContainsKey(questId))
                    return false;

                lock (_progressLock)
                {
                    if (!_playerQuestProgress.ContainsKey(characterId))
                        _playerQuestProgress[characterId] = new Dictionary<int, QuestData.PlayerProgress>();

                    if (_playerQuestProgress[characterId].ContainsKey(questId))
                    {
                        var existing = _playerQuestProgress[characterId][questId];
                        if (existing.Status == QuestStatus.InProgress)
                            return false; // Ya iniciada
                    }

                    _playerQuestProgress[characterId][questId] = new QuestData.PlayerProgress
                    {
                        CharacterId = characterId,
                        Status = QuestStatus.InProgress,
                        Progress = 0,
                        StartedAt = DateTime.UtcNow,
                        TimesCompleted = 0
                    };

                    return true;
                }
            });
        }

        public async Task<bool> UpdateQuestProgressAsync(int characterId, int questId, int progressDelta)
        {
            return await Task.Run(() =>
            {
                lock (_progressLock)
                {
                    if (!_playerQuestProgress.TryGetValue(characterId, out var quests))
                        return false;

                    if (!quests.TryGetValue(questId, out var progress))
                        return false;

                    progress.Progress += progressDelta;
                    return true;
                }
            });
        }

        public async Task<bool> CompleteQuestAsync(int characterId, int questId)
        {
            return await Task.Run(() =>
            {
                if (!_questDatabase.ContainsKey(questId))
                    return false;

                lock (_progressLock)
                {
                    if (!_playerQuestProgress.TryGetValue(characterId, out var quests))
                        return false;

                    if (!quests.TryGetValue(questId, out var progress))
                        return false;

                    if (progress.Status != QuestStatus.InProgress)
                        return false;

                    progress.Status = QuestStatus.Completed;
                    progress.CompletedAt = DateTime.UtcNow;
                    progress.TimesCompleted++;

                    return true;
                }
            });
        }

        public async Task<QuestRewardResult?> ClaimQuestRewardAsync(int characterId, int questId)
        {
            return await Task.Run(() =>
            {
                if (!_questDatabase.TryGetValue(questId, out var questData))
                    return null;

                lock (_progressLock)
                {
                    if (!_playerQuestProgress.TryGetValue(characterId, out var quests))
                        return null;

                    if (!quests.TryGetValue(questId, out var progress))
                        return null;

                    if (progress.Status != QuestStatus.Completed)
                        return null;

                    if (progress.ClaimedAt.HasValue)
                        return null; // Ya reclamada

                    progress.Status = QuestStatus.Claimed;
                    progress.ClaimedAt = DateTime.UtcNow;

                    var rewardItems = questData.RewardItemIds
                        .Where(id => _itemDatabase.ContainsKey(id))
                        .Select(id => _itemDatabase[id])
                        .ToList();

                    return new QuestRewardResult
                    {
                        Success = true,
                        Message = "Recompensa reclamada exitosamente",
                        RewardZen = questData.RewardZen,
                        RewardExp = questData.RewardExp,
                        RewardBoundDiamonds = questData.RewardBoundDiamonds,
                        RewardItems = rewardItems
                    };
                }
            });
        }

        public async Task<List<QuestData>> GetActiveQuestsAsync(int characterId)
        {
            return await Task.Run(() =>
            {
                lock (_progressLock)
                {
                    if (!_playerQuestProgress.TryGetValue(characterId, out var quests))
                        return new List<QuestData>();

                    var activeQuestIds = quests
                        .Where(kvp => kvp.Value.Status == QuestStatus.InProgress)
                        .Select(kvp => kvp.Key)
                        .ToList();

                    return activeQuestIds
                        .Where(id => _questDatabase.ContainsKey(id))
                        .Select(id => _questDatabase[id])
                        .ToList();
                }
            });
        }

        public async Task<Dictionary<int, QuestData.PlayerProgress>> GetAllQuestProgressAsync(int characterId)
        {
            return await Task.Run(() =>
            {
                lock (_progressLock)
                {
                    if (_playerQuestProgress.TryGetValue(characterId, out var quests))
                        return new Dictionary<int, QuestData.PlayerProgress>(quests);

                    return new Dictionary<int, QuestData.PlayerProgress>();
                }
            });
        }

        private bool IsQuestBlocked(int characterId, int questId)
        {
            lock (_progressLock)
            {
                if (!_playerQuestProgress.TryGetValue(characterId, out var quests))
                    return false;

                if (!quests.TryGetValue(questId, out var progress))
                    return false;

                if (_questDatabase.TryGetValue(questId, out var questData))
                {
                    if (questData.CooldownHours > 0 && progress.ClaimedAt.HasValue)
                    {
                        var nextAvailableTime = progress.ClaimedAt.Value.AddHours(questData.CooldownHours);
                        return DateTime.UtcNow < nextAvailableTime;
                    }
                }

                return false;
            }
        }
    }
}
