using System.Text.Json;

namespace MuPegaso.GameServer.Persistence
{
    public sealed class SkillSlotStore
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _mutex = new(1, 1);
        private Dictionary<string, int[]> _cache = new(StringComparer.OrdinalIgnoreCase);

        public SkillSlotStore(string filePath)
        {
            _filePath = filePath;
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            await _mutex.WaitAsync(cancellationToken);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
                if (!File.Exists(_filePath))
                {
                    await File.WriteAllTextAsync(_filePath, "{}", cancellationToken);
                    _cache = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
                    return;
                }

                string json = await File.ReadAllTextAsync(_filePath, cancellationToken);
                _cache = JsonSerializer.Deserialize<Dictionary<string, int[]>>(json) ??
                         new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
            }
            finally
            {
                _mutex.Release();
            }
        }

        public async Task<int[]> GetSlotsAsync(string accountName, CancellationToken cancellationToken = default)
        {
            await _mutex.WaitAsync(cancellationToken);
            try
            {
                if (_cache.TryGetValue(accountName, out var slots))
                    return slots.ToArray();
                return Array.Empty<int>();
            }
            finally
            {
                _mutex.Release();
            }
        }

        public async Task SaveSlotsAsync(string accountName, IReadOnlyList<int> slots, CancellationToken cancellationToken = default)
        {
            await _mutex.WaitAsync(cancellationToken);
            try
            {
                _cache[accountName] = slots.ToArray();
                string json = JsonSerializer.Serialize(_cache, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(_filePath, json, cancellationToken);
            }
            finally
            {
                _mutex.Release();
            }
        }

        public async Task SaveSlotAsync(string accountName, int slotIndex, int skillId, CancellationToken cancellationToken = default)
        {
            await _mutex.WaitAsync(cancellationToken);
            try
            {
                if (!_cache.TryGetValue(accountName, out var slots))
                    slots = Array.Empty<int>();

                int size = Math.Max(slotIndex + 1, slots.Length);
                var updated = new int[size];
                Array.Copy(slots, updated, slots.Length);
                updated[slotIndex] = skillId;

                _cache[accountName] = updated;
                string json = JsonSerializer.Serialize(_cache, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(_filePath, json, cancellationToken);
            }
            finally
            {
                _mutex.Release();
            }
        }
    }
}
