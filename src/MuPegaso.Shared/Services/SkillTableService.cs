using System.Globalization;

namespace MuPegaso.Shared.Services
{
    /// <summary>
    /// Tabla de skills para validación server-authoritative.
    /// Compatible con TXT tab-delimited.
    /// </summary>
    public sealed class SkillTableService
    {
        private readonly Dictionary<int, SkillTableEntry> _byId = new();
        private readonly Dictionary<string, int> _headerIndex = new(StringComparer.OrdinalIgnoreCase);

        public int Count => _byId.Count;

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Skill table file not found.", filePath);

            _byId.Clear();
            _headerIndex.Clear();

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
                return;

            string headerLine = lines[0].TrimStart('/').Trim();
            string[] headerParts = headerLine.Split('\t');
            for (int i = 0; i < headerParts.Length; i++)
            {
                string key = headerParts[i].Trim();
                if (!_headerIndex.ContainsKey(key))
                    _headerIndex[key] = i;
            }

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] cols = line.Split('\t');
                int skillId = GetInt(cols, "SkillIndex");
                if (skillId <= 0)
                    skillId = GetInt(cols, "Id");
                if (skillId <= 0)
                    continue;

                var entry = new SkillTableEntry
                {
                    SkillId = skillId,
                    SkillName = GetString(cols, "SkillName"),
                    ManaCost = GetInt(cols, "Mana"),
                    CooldownMs = GetInt(cols, "Cooldown"),
                    MinLevel = GetInt(cols, "ReqLevel")
                };

                _byId[skillId] = entry;
            }
        }

        public void SeedFromConstants(IEnumerable<int> skillIds)
        {
            foreach (int id in skillIds)
            {
                if (id <= 0 || _byId.ContainsKey(id))
                    continue;
                _byId[id] = new SkillTableEntry { SkillId = id, SkillName = $"Skill_{id}" };
            }
        }

        public bool Exists(int skillId) => _byId.ContainsKey(skillId);

        public bool TryGet(int skillId, out SkillTableEntry entry) => _byId.TryGetValue(skillId, out entry!);

        private int GetInt(string[] cols, string headerName)
        {
            if (!_headerIndex.TryGetValue(headerName, out int idx) || idx < 0 || idx >= cols.Length)
                return 0;
            string raw = cols[idx].Trim();
            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                return value;
            return 0;
        }

        private string GetString(string[] cols, string headerName)
        {
            if (!_headerIndex.TryGetValue(headerName, out int idx) || idx < 0 || idx >= cols.Length)
                return string.Empty;
            return cols[idx].Trim();
        }
    }

    public sealed class SkillTableEntry
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public int ManaCost { get; set; }
        public int CooldownMs { get; set; }
        public int MinLevel { get; set; }
    }
}
