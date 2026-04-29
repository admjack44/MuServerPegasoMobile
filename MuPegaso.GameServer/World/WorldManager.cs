using System.Collections.Concurrent;
using MuPegaso.Shared;

namespace MuPegaso.GameServer.World
{
    public class WorldManager
    {
        // Usamos ConcurrentDictionary para que sea seguro manejar muchos jugadores a la vez
        private readonly ConcurrentDictionary<string, CharacterData> _onlineCharacters = new();

        public void AddCharacter(CharacterData character)
        {
            if (_onlineCharacters.TryAdd(character.Name, character))
            {
                Console.WriteLine($"[World] {character.Name} ha ingresado al mundo.");
            }
        }

        public void RemoveCharacter(string name)
        {
            if (_onlineCharacters.TryRemove(name, out _))
            {
                Console.WriteLine($"[World] {name} ha salido del mundo.");
            }
        }

        public int GetOnlineCount() => _onlineCharacters.Count;
    }
}