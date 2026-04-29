using MySql.Data.MySqlClient;
using Dapper;
using MuPegaso.Shared;
using System.Data;

namespace MuPegaso.DataServer
{
    public class CharacterRepository
    {
        private readonly string _connectionString;

        public CharacterRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Método para obtener la conexión
        private IDbConnection Connection => new MySqlConnection(_connectionString);

        // Obtener personaje por nombre (Capa de Seguridad)
        public async Task<CharacterData?> GetByNameAsync(string name)
        {
            using var db = Connection;
            const string sql = "SELECT * FROM characters WHERE Name = @Name";
            return await db.QueryFirstOrDefaultAsync<CharacterData>(sql, new { Name = name });
        }

        // Guardar o actualizar personaje (Persistencia)
        public async Task SaveAsync(CharacterData character)
        {
            using var db = Connection;
            const string sql = @"
                UPDATE characters 
                SET Level = @Level, Experience = @Experience, 
                    MapId = @MapId, PosX = @PosX, PosY = @PosY, 
                    Inventory = @Inventory 
                WHERE Name = @Name";

            await db.ExecuteAsync(sql, character);
        }
    }
}