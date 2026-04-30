using MySql.Data.MySqlClient;
using Dapper;
using MuPegaso.Shared;
using MuPegaso.Shared.Database;
using System.Data;
using System.Text;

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

        public async Task SaveDirtyAsync(CharacterDirtyPatch patch)
        {
            if (patch == null || patch.DirtyFields == CharacterDirtyFields.None || string.IsNullOrWhiteSpace(patch.Name))
                return;

            using var db = Connection;
            var sqlBuilder = new StringBuilder("UPDATE characters SET ");
            var parameters = new DynamicParameters();
            parameters.Add("Name", patch.Name);

            bool first = true;
            void AddSet(string column, string parameterName, object value)
            {
                if (!first) sqlBuilder.Append(", ");
                sqlBuilder.Append(column).Append(" = @").Append(parameterName);
                parameters.Add(parameterName, value);
                first = false;
            }

            if (patch.DirtyFields.HasFlag(CharacterDirtyFields.Zen))
                AddSet("Zen", "Zen", patch.Zen);

            if (patch.DirtyFields.HasFlag(CharacterDirtyFields.Experience))
                AddSet("Experience", "Experience", patch.Experience);

            if (patch.DirtyFields.HasFlag(CharacterDirtyFields.Inventory))
                AddSet("Inventory", "Inventory", patch.Inventory ?? string.Empty);

            sqlBuilder.Append(" WHERE Name = @Name");
            await db.ExecuteAsync(sqlBuilder.ToString(), parameters);
        }
    }
}