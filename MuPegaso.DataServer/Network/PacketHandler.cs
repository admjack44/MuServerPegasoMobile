using MuPegaso.Shared;
using System.Text.Json; // Usaremos JSON por ahora para facilitar la depuración

namespace MuPegaso.DataServer.Network
{
    public static class PacketHandler
    {
        public static async Task HandleRequest(Stream stream, CharacterRepository repository)
        {
            using var reader = new StreamReader(stream);
            using var writer = new StreamWriter(stream) { AutoFlush = true };

            // Leemos el nombre del personaje que pide el GameServer
            string? characterName = await reader.ReadLineAsync();

            if (!string.IsNullOrEmpty(characterName))
            {
                Console.WriteLine($"[Petición] Buscando personaje: {characterName}");
                var character = await repository.GetByNameAsync(characterName);

                // Serializamos y enviamos la respuesta
                string jsonResponse = JsonSerializer.Serialize(character);
                await writer.WriteLineAsync(jsonResponse);
            }
        }
    }
}