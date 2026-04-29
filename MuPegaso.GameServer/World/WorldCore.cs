using System.Collections.Concurrent;
using MuPegaso.Shared;
using MuPegaso.GameServer.Network;

namespace MuPegaso.GameServer.World
{
    public class Player
    {
        public int SessionId { get; set; }
        public CharacterData Data { get; set; } = new();
        public ClientSession? Session { get; set; }

        // Atributos de Batalla (Calculados)
        public int AttackPower => (Data.Str / 4) + (Data.Class == CharacterClass.DarkLord ? Data.Cmd / 10 : 0);
        public int Defense => Data.Agi / 3;

        public void CalculateCP()
        {
            // Fórmula Clon Monarch: Suma ponderada de stats + nivel
            int baseCP = (Data.Level * 10) + (Data.Str + Data.Agi + Data.Vit + Data.Ene + Data.Cmd) * 2;
            Data.CombatPower = baseCP + (Data.VipLevel * 500);
        }

        public void Update(long dt)
        {
            // Lógica de regeneración y validación de estado
            CalculateCP();
        }

        public async Task SyncCurrencies()
        {
            if (Session == null) return;
            await Session.Send(PacketFactory.Create(OpCode.S_SyncCurrencies, bw => {
                bw.Write(Data.Zen);
                bw.Write(Data.BoundDiamonds);
                bw.Write(Data.UnboundDiamonds);
            }));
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
        public void UpdateAll(long dt) { foreach (var p in Players.Values) p.Update(dt); }
    }
}