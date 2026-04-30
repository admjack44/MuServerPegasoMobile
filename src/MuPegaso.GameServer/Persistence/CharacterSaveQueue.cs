using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Channels;
using MuPegaso.Shared.Database;

namespace MuPegaso.GameServer.Persistence
{
    public interface ICharacterSaveQueue
    {
        void Enqueue(CharacterDirtyPatch patch);
    }

    /// <summary>
    /// Offloads DB persistence to an async worker so GameLoop never blocks on I/O.
    /// </summary>
    public sealed class CharacterSaveQueue : ICharacterSaveQueue
    {
        private readonly Channel<CharacterDirtyPatch> queue;
        private readonly string dataServerHost;
        private readonly int dataServerPort;

        public CharacterSaveQueue(string dataServerHost, int dataServerPort, int capacity = 2048)
        {
            this.dataServerHost = dataServerHost;
            this.dataServerPort = dataServerPort;
            queue = Channel.CreateBounded<CharacterDirtyPatch>(new BoundedChannelOptions(capacity)
            {
                SingleReader = true,
                SingleWriter = false,
                FullMode = BoundedChannelFullMode.DropOldest
            });
        }

        public void Enqueue(CharacterDirtyPatch patch)
        {
            if (patch == null || patch.DirtyFields == CharacterDirtyFields.None)
                return;

            queue.Writer.TryWrite(patch);
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            return Task.Run(() => ProcessLoopAsync(cancellationToken), cancellationToken);
        }

        private async Task ProcessLoopAsync(CancellationToken cancellationToken)
        {
            await foreach (var patch in queue.Reader.ReadAllAsync(cancellationToken))
            {
                try
                {
                    await SavePatchToDataServerAsync(patch, cancellationToken);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[PERSISTENCE] Error guardando patch de {patch.Name}: {ex.Message}");
                }
            }
        }

        private async Task SavePatchToDataServerAsync(CharacterDirtyPatch patch, CancellationToken cancellationToken)
        {
            using var client = new TcpClient();
            await client.ConnectAsync(dataServerHost, dataServerPort, cancellationToken);

            using var stream = client.GetStream();
            using var writer = new StreamWriter(stream) { AutoFlush = true };
            using var reader = new StreamReader(stream);

            string json = JsonSerializer.Serialize(patch);
            await writer.WriteLineAsync($"SAVE|{json}");
            _ = await reader.ReadLineAsync(cancellationToken); // ACK, intentionally ignored
        }
    }
}
