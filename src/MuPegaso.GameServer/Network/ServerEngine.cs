using System.Net;
using System.Net.Sockets;
using System.IO;
using MuPegaso.GameServer.Combat;
using MuPegaso.GameServer.Drop;
using MuPegaso.GameServer.Persistence;
using MuPegaso.Shared.Network;
using MuPegaso.Shared.Services;
using MuPegaso.GameServer.World;

namespace MuPegaso.GameServer.Network
{
    // Definición de ClientSession única
    public class ClientSession
    {
        public TcpClient Tcp { get; set; } = null!;
        public int PlayerId { get; set; }
        public string AccountName { get; set; } = "ADMJack";
        public async Task Send(byte[] data) => await Tcp.GetStream().WriteAsync(data, 0, data.Length);
    }

    public class ServerEngine
    {
        private readonly TcpListener _listener;
        private readonly PacketProcessor _processor;
        private readonly EntityManager _entities;

        public ServerEngine(
            int port,
            EntityManager entities,
            CombatService combatService,
            DropManager dropManager,
            SkillSlotStore skillSlotStore,
            ItemTableService itemTableService,
            SkillTableService skillTableService)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _entities = entities;
            _processor = new PacketProcessor(entities, combatService, dropManager, skillSlotStore, itemTableService, skillTableService);
        }

        public async Task Run()
        {
            _listener.Start();
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [GOD MODE] Servidor Online en Puerto 55901");
            while (true)
            {
                var client = await _listener.AcceptTcpClientAsync();
                _ = HandleClient(client);
            }
        }

        private async Task HandleClient(TcpClient tcp)
        {
            var session = new ClientSession { Tcp = tcp };
            var stream = tcp.GetStream();
            var reader = new BinaryReader(stream);
            try
            {
                while (tcp.Connected)
                {
                    if (stream.DataAvailable)
                    {
                        ushort size = reader.ReadUInt16();
                        if (size < 3)
                            continue;

                        byte[] raw = reader.ReadBytes(size - 2);
                        if (raw.Length != size - 2)
                            break;

                        var packet = BasePacket.FromRaw(raw);
                        using var payloadStream = new MemoryStream(packet.Payload);
                        using var payloadReader = new BinaryReader(payloadStream);
                        await _processor.Process(session, packet.Code, payloadReader);
                    }
                    await Task.Delay(10);
                }
            }
            catch { /* Desconexión */ }
            finally { _entities.RemovePlayer(session.PlayerId); }
        }
    }
}