using System.Text.Json;
using MuPegaso.Shared.Models;

namespace MuPegaso.GameServer.Drop
{
    public sealed class DropManager
    {
        private readonly Dictionary<(int monsterId, int mapId), MonsterDropRule> _rules = new();
        private readonly DropRates _rates = new();
        private readonly Random _rng = new();

        public async Task LoadAsync(string jsonPath, CancellationToken cancellationToken = default)
        {
            if (!File.Exists(jsonPath))
                throw new FileNotFoundException($"Drop config not found: {jsonPath}");

            string json = await File.ReadAllTextAsync(jsonPath, cancellationToken);
            var config = JsonSerializer.Deserialize<DropConfig>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (config == null)
                throw new InvalidOperationException("Drop config is invalid JSON.");

            _rules.Clear();
            _rates.LuckRate = config.Rates.LuckRate;
            _rates.ExcellentRate = config.Rates.ExcellentRate;
            _rates.LifeRate = config.Rates.LifeRate;
            _rates.DropBaseRate = config.Rates.DropBaseRate;

            foreach (var rule in config.Rules)
            {
                _rules[(rule.MonsterId, rule.MapId)] = rule;
            }
        }

        public IReadOnlyList<DroppedItem> ResolveDrops(int monsterId, int mapId)
        {
            if (!_rules.TryGetValue((monsterId, mapId), out var rule))
                return Array.Empty<DroppedItem>();

            double roll = _rng.NextDouble() * 100.0;
            if (roll > Math.Clamp(rule.DropRateOverride ?? _rates.DropBaseRate, 0, 100))
                return Array.Empty<DroppedItem>();

            int dropsCount = Math.Clamp(_rng.Next(rule.MinDrops, rule.MaxDrops + 1), 0, 10);
            var results = new List<DroppedItem>(dropsCount);
            for (int i = 0; i < dropsCount; i++)
            {
                var itemRef = RollItem(rule.Items);
                if (itemRef == null)
                    continue;

                var item = new DroppedItem
                {
                    ItemId = itemRef.ItemId,
                    ItemLevel = (byte)Math.Clamp(_rng.Next(itemRef.MinLevel, itemRef.MaxLevel + 1), 0, 15),
                    Luck = Roll(_rates.LuckRate),
                    LifeOptionLevel = Roll(_rates.LifeRate) ? RollLifeLevel() : 0,
                    ExcellentOptionsMask = Roll(_rates.ExcellentRate) ? RollExcellentMask() : (byte)0
                };

                results.Add(item);
            }

            return results;
        }

        private ItemDropRef? RollItem(IReadOnlyList<ItemDropRef> pool)
        {
            if (pool == null || pool.Count == 0)
                return null;

            double sum = 0;
            for (int i = 0; i < pool.Count; i++)
                sum += Math.Max(0.0001, pool[i].Weight);

            double pivot = _rng.NextDouble() * sum;
            double current = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                current += Math.Max(0.0001, pool[i].Weight);
                if (pivot <= current)
                    return pool[i];
            }

            return pool[^1];
        }

        private bool Roll(double percent) => _rng.NextDouble() * 100.0 <= percent;

        private int RollLifeLevel()
        {
            int[] levels = { 4, 8, 12, 16, 20, 24, 28 };
            return levels[_rng.Next(0, levels.Length)];
        }

        private byte RollExcellentMask()
        {
            // 1 to 3 excellent options (Mu Monarch style spread)
            int options = _rng.Next(1, 4);
            byte mask = 0;
            while (CountBits(mask) < options)
            {
                int bit = _rng.Next(0, 6);
                mask |= (byte)(1 << bit);
            }
            return mask;
        }

        private static int CountBits(byte value)
        {
            int count = 0;
            byte current = value;
            while (current != 0)
            {
                count += current & 1;
                current >>= 1;
            }
            return count;
        }
    }

    public sealed class DroppedItem
    {
        public int ItemId { get; set; }
        public byte ItemLevel { get; set; }
        public bool Luck { get; set; }
        public int LifeOptionLevel { get; set; }
        public byte ExcellentOptionsMask { get; set; }
    }

    public sealed class DropConfig
    {
        public DropRates Rates { get; set; } = new();
        public List<MonsterDropRule> Rules { get; set; } = new();
    }

    public sealed class DropRates
    {
        public double DropBaseRate { get; set; } = 40;
        public double LuckRate { get; set; } = 15;
        public double ExcellentRate { get; set; } = 6;
        public double LifeRate { get; set; } = 8;
    }

    public sealed class MonsterDropRule
    {
        public int MonsterId { get; set; }
        public int MapId { get; set; }
        public int MinDrops { get; set; } = 1;
        public int MaxDrops { get; set; } = 1;
        public double? DropRateOverride { get; set; }
        public List<ItemDropRef> Items { get; set; } = new();
    }

    public sealed class ItemDropRef
    {
        public int ItemId { get; set; }
        public int MinLevel { get; set; }
        public int MaxLevel { get; set; }
        public double Weight { get; set; } = 1;
    }
}
