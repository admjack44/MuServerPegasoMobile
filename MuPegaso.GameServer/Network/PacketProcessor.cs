using System.IO;
using System.Net.Sockets;
using System.Text.Json;
using MuPegaso.Shared.Network;
using MuPegaso.GameServer.World;
using MuPegaso.Shared;

namespace MuPegaso.GameServer.Network
{
    public class PacketProcessor
    {
        private readonly EntityManager _entities;

        public PacketProcessor(EntityManager entities) => _entities = entities;

        public async Task Process(ClientSession session, OpCode code, BinaryReader reader)
        {
            switch (code)
            {
                case OpCode.C_CharacterSelect:
                    string charName = reader.ReadString();
                    Console.WriteLine($"[LOGIC] Solicitando datos de: {charName} al DataServer...");

                    // 1. Pedir datos al DataServer (MySQL)
                    var characterData = await FetchCharacterFromDataServer(charName);

                    if (characterData != null)
                    {
                        // 2. Crear instancia de Player con datos reales de la DB
                        var player = new Player
                        {
                            Name = characterData.Name,
                            X = (short)characterData.PosX,
                            Y = (short)characterData.PosY,
                            HP = 100, // Podrías cargar esto de la DB también
                            MaxHP = 100,
                            Session = session
                        };

                        int id = _entities.AddPlayer(player);
                        session.PlayerId = id;

                        // 3. Responder a Unity con el ID de Mundo y Stats
                        await session.Send(PacketFactory.Create(OpCode.S_CharacterData, bw => {
                            bw.Write(id);
                            bw.Write(player.X);
                            bw.Write(player.Y);
                            bw.Write(player.HP);
                            bw.Write(player.MaxHP);
                        }));

                        Console.WriteLine($"[WORLD] {charName} ha entrado al mapa (ID:{id})");
                    }
                    break;

                case OpCode.C_Move:
                    if (_entities.Players.TryGetValue(session.PlayerId, out var p))
                    {
                        p.X = reader.ReadInt16();
                        p.Y = reader.ReadInt16();
                        // Aquí iría el Broadcast a otros jugadores cercanos
                    }
                    break;
            }
        }

        private async Task<CharacterData?> FetchCharacterFromDataServer(string name)
        {
            try
            {
                using var client = new TcpClient("127.0.0.1", 55960);
                using var stream = client.GetStream();
                using var writer = new StreamWriter(stream) { AutoFlush = true };
                using var reader = new StreamReader(stream);

                await writer.WriteLineAsync(name);
                string? json = await reader.ReadLineAsync();

                if (!string.IsNullOrEmpty(json) && json != "null")
                {
                    return JsonSerializer.Deserialize<CharacterData>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Fallo al conectar con DataServer: {ex.Message}");
            }
            return null;
        }
    }
}