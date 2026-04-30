using System.Collections.Concurrent;
using MuPegaso.GameServer.Network;
using MuPegaso.GameServer.Persistence;
using MuPegaso.Shared;
using MuPegaso.Shared.Database;

namespace MuPegaso.GameServer.World
{
    public sealed class Character
    {
        private CharacterDirtyFields _dirtyFields;

        public Character(CharacterData data)
        {
            Data = data;
        }

        public CharacterData Data { get; }
        public CharacterDirtyFields DirtyFields => _dirtyFields;

        public void SetZen(long value)
        {
            if (Data.Zen == value) return;
            Data.Zen = value;
            _dirtyFields |= CharacterDirtyFields.Zen;
        }

        public void SetExperience(long value)
        {
            if (Data.Experience == value) return;
            Data.Experience = value;
            _dirtyFields |= CharacterDirtyFields.Experience;
        }

        public void SetInventory(string value)
        {
            var normalized = value ?? string.Empty;
            if (Data.Inventory == normalized) return;
            Data.Inventory = normalized;
            _dirtyFields |= CharacterDirtyFields.Inventory;
        }

        public CharacterDirtyPatch? TakeDirtyPatch()
        {
            if (_dirtyFields == CharacterDirtyFields.None)
                return null;

            var patch = new CharacterDirtyPatch
            {
                Name = Data.Name,
                DirtyFields = _dirtyFields,
                Zen = Data.Zen,
                Experience = Data.Experience,
                Inventory = Data.Inventory
            };

            _dirtyFields = CharacterDirtyFields.None;
            return patch;
        }
    }

    public class Player
    {
        public int SessionId { get; set; }
        public int MonsterId { get; set; } = -1;
        public bool IsMonster => MonsterId > 0;
        public Character Character { get; set; } = new Character(new CharacterData());
        public string Name
        {
            get => Character.Data.Name;
            set => Character.Data.Name = value;
        }
        public short X
        {
            get => Character.Data.PosX;
            set => Character.Data.PosX = value;
        }
        public short Y
        {
            get => Character.Data.PosY;
            set => Character.Data.PosY = value;
        }
        public float HP { get; set; } = 100;
        public float MaxHP { get; set; } = 100;
        public float MP { get; set; } = 100;
        public float MaxMP { get; set; } = 100;
        public ClientSession? Session { get; set; }
        internal long LastPersistUnixMs { get; set; }
        internal long LastAttackUnixMs { get; set; }
        public Dictionary<int, int> EquippedItems { get; } = new();
        public int EquippedWeaponSkillIndex { get; set; }

        public void AddZen(long value) => Character.SetZen(Character.Data.Zen + value);
        public void AddExperience(long value) => Character.SetExperience(Character.Data.Experience + value);
        public void SetInventory(string value) => Character.SetInventory(value);

        // El latido individual del jugador
        public void Update(long deltaTime)
        {
            // Regeneración Pro: Recupera un poco de HP cada tick
            if (HP < MaxHP)
            {
                HP += 0.05f; // Ajusta este valor para la velocidad de regen
                if (HP > MaxHP) HP = MaxHP;
            }
        }
    }

    public class EntityManager
    {
        private readonly ICharacterSaveQueue _saveQueue;
        public ConcurrentDictionary<int, Player> Players = new();
        private int _idCounter = 1000;

        public EntityManager(ICharacterSaveQueue saveQueue)
        {
            _saveQueue = saveQueue;
        }

        public int AddPlayer(Player p)
        {
            p.SessionId = Interlocked.Increment(ref _idCounter);
            Players.TryAdd(p.SessionId, p);
            return p.SessionId;
        }

        public void RemovePlayer(int id) => Players.TryRemove(id, out _);

        // ESTE ES EL MÉTODO QUE FALTABA
        public void UpdateAll(long deltaTime)
        {
            foreach (var player in Players.Values)
            {
                player.Update(deltaTime);

                // Persistencia async con throttling por jugador para no spamear DB.
                var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                if (now - player.LastPersistUnixMs < 1000)
                    continue;

                var patch = player.Character.TakeDirtyPatch();
                if (patch != null)
                {
                    player.LastPersistUnixMs = now;
                    _saveQueue.Enqueue(patch);
                }
            }
        }
    }
}