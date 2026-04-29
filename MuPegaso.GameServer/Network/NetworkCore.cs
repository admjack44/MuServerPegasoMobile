using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using MuPegaso.Shared;
using MuPegaso.GameServer.World;

namespace MuPegaso.GameServer.Network
{
    public class ClientSession
    {
        public TcpClient Tcp { get; set; } = null!;
        public int PlayerId { get; set; }
        public async Task Send(byte[] d)
        {
            if (Tcp.Connected) await Tcp.GetStream().WriteAsync(d, 0, d.Length);
        }
    }

    public class ServerEngine
    {
        private readonly TcpListener _listener;
        private readonly EntityManager _entities;

        public ServerEngine(int port, EntityManager entities)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _entities = entities;
        }

        public async Task Run()
        {
            _listener.Start();
            while (true)
            {
                var tcp = await _listener.AcceptTcpClientAsync();
                _ = HandleClient(tcp);
            }
        }

        private async Task HandleClient(TcpClient tcp)
        {
            var session = new ClientSession { Tcp = tcp };
            using var stream = tcp.GetStream();
            var reader = new BinaryReader(stream);
            try
            {
                while (tcp.Connected)
                {
                    if (stream.DataAvailable)
                    {
                        reader.ReadUInt16(); // Skip size
                        var code = (OpCode)reader.ReadByte();

                        if (code == OpCode.C_CharacterSelect)
                        {
                            string name = reader.ReadString();
                            var data = await RequestDataFromDB(name);
                            if (data != null)
                            {
                                var p = new Player { Data = data, Session = session };
                                p.CalculateCP();
                                session.PlayerId = _entities.AddPlayer(p);

                                // Envío inicial estilo Monarch (Datos + CP + Monedas)
                                await session.Send(PacketFactory.Create(OpCode.S_CharacterData, bw => {
                                    bw.Write(p.SessionId);
                                    bw.Write(p.Data.CombatPower);
                                    bw.Write((byte)p.Data.Class);
                                }));
                                await p.SyncCurrencies();
                            }
                        }
                    }
                    await Task.Delay(10);
                }
            }
            catch { }
            finally { _entities.RemovePlayer(session.PlayerId); }
        }

        private async Task<CharacterData?> RequestDataFromDB(string name)
        {
            try
            {
                using var c = new TcpClient("127.0.0.1", 55960);
                using var s = c.GetStream();
                await new StreamWriter(s) { AutoFlush = true }.WriteLineAsync(name);
                string? j = await new StreamReader(s).ReadLineAsync();
                return j != null ? JsonSerializer.Deserialize<CharacterData>(j) : null;
            }
            catch { return null; }
        }
    }
}