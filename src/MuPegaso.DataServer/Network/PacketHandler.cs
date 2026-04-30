using MuPegaso.Shared;
using MuPegaso.Shared.Database;
using System.Text.Json; // Usaremos JSON por ahora para facilitar la depuración

namespace MuPegaso.DataServer.Network
{
    public static class PacketHandler
    {
        public static async Task HandleRequest(Stream stream, CharacterRepository repository)
        {
            using var reader = new StreamReader(stream);
            using var writer = new StreamWriter(stream) { AutoFlush = true };

            // Protocolo simple por línea:
            // GET|<characterName>
            // SAVE|<json CharacterDirtyPatch>
            string? request = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(request))
                return;

            if (request.StartsWith("GET|", StringComparison.Ordinal))
            {
                var characterName = request.Substring(4);
                Console.WriteLine($"[Petición] Buscando personaje: {characterName}");
                var character = await repository.GetByNameAsync(characterName);

                // Serializamos y enviamos la respuesta
                string jsonResponse = JsonSerializer.Serialize(character);
                await writer.WriteLineAsync(jsonResponse);
                return;
            }

            if (request.StartsWith("SAVE|", StringComparison.Ordinal))
            {
                var json = request.Substring(5);
                var patch = JsonSerializer.Deserialize<CharacterDirtyPatch>(json);
                if (patch != null)
                {
                    await repository.SaveDirtyAsync(patch);
                    await writer.WriteLineAsync("OK");
                }
                else
                {
                    await writer.WriteLineAsync("ERR_INVALID_PATCH");
                }
                return;
            }

            await writer.WriteLineAsync("ERR_UNKNOWN_COMMAND");
        }
    }
}