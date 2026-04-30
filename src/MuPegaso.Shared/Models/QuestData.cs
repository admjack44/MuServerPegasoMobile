using System;
using System.Collections.Generic;

namespace MuPegaso.Shared.Models
{
    public enum QuestType
    {
        MainStory,
        DailyQuest
    }

    public enum QuestStatus
    {
        InProgress,
        Completed,
        Claimed
    }

    public sealed class ShopItemData
    {
        public int ItemId { get; set; }
        public string Name { get; set; } = "";
    }

    public sealed class QuestData
    {
        public int QuestId { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public QuestType Type { get; set; }
        public int RequiredLevel { get; set; }
        public int MinimumCombatPower { get; set; }
        public int TargetKills { get; set; }
        public int TargetDistance { get; set; }
        public long RewardZen { get; set; }
        public int RewardExp { get; set; }
        public int RewardBoundDiamonds { get; set; }
        public int MaxCompletions { get; set; }
        public int CooldownHours { get; set; }
        public List<int> RewardItemIds { get; set; } = new();

        public sealed class PlayerProgress
        {
            public int CharacterId { get; set; }
            public QuestStatus Status { get; set; }
            public int Progress { get; set; }
            public DateTime StartedAt { get; set; }
            public DateTime? CompletedAt { get; set; }
            public DateTime? ClaimedAt { get; set; }
            public int TimesCompleted { get; set; }
        }
    }
}
