using System.Collections.Concurrent;
using MuPegaso.GameServer.Network;

namespace MuPegaso.GameServer.World
{
    public class Player
    {
        public int SessionId { get; set; }
        public string Name { get; set; } = "";
        public short X { get; set; } = 125;
        public short Y { get; set; } = 125;
        public float HP { get; set; } = 100;
        public float MaxHP { get; set; } = 100;
        public ClientSession? Session { get; set; }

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
        public ConcurrentDictionary<int, Player> Players = new();
        private int _idCounter = 1000;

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
            }
        }
    }
}