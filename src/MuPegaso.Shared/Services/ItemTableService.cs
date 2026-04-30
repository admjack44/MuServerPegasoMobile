using System.Globalization;

namespace MuPegaso.Shared.Services
{
    /// <summary>
    /// Carga y consulta la tabla legacy item.txt (formato MU tab-delimited).
    /// </summary>
    public sealed class ItemTableService
    {
        private readonly Dictionary<int, ItemTableEntry> _byId = new();
        private readonly Dictionary<string, int> _headerIndex = new(StringComparer.OrdinalIgnoreCase);

        public int Count => _byId.Count;

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Item table file not found.", filePath);

            _byId.Clear();
            _headerIndex.Clear();

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
                return;

            string headerLine = lines[0].TrimStart('/').Trim();
            string[] headerParts = SplitTab(headerLine);
            for (int i = 0; i < headerParts.Length; i++)
            {
                string key = headerParts[i].Trim();
                if (!_headerIndex.ContainsKey(key))
                    _headerIndex[key] = i;
            }

            for (int lineIndex = 1; lineIndex < lines.Length; lineIndex++)
            {
                string line = lines[lineIndex];
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] cols = SplitTab(line);
                int itemIndex = GetInt(cols, "ItemIndex");
                int subGroup = GetInt(cols, "ItemSubGroup");
                int subIndex = GetInt(cols, "ItemSubIndex");
                int itemId = (subGroup * 512) + subIndex;

                var entry = new ItemTableEntry
                {
                    ItemId = itemId,
                    ItemIndex = itemIndex,
                    ItemSubGroup = subGroup,
                    ItemSubIndex = subIndex,
                    ItemName = GetString(cols, "ItemName"),
                    Type = GetInt(cols, "Type"),
                    Slot = GetInt(cols, "Slot"),
                    SkillIndex = GetInt(cols, "SkillIndex"),
                    ReqLevel = GetInt(cols, "LvlReq"),
                    ReqStr = GetInt(cols, "ReqSTR"),
                    ReqAgi = GetInt(cols, "ReqAGI"),
                    ReqEne = GetInt(cols, "ReqENE"),
                    ReqVit = GetInt(cols, "ReqVIT"),
                    ReqCmd = GetInt(cols, "ReqCMD"),
                    Tradeable = GetInt(cols, "Tradeable") == 1,
                    Storeable = GetInt(cols, "Storeable") == 1,
                    Warehouse = GetInt(cols, "Warehouse") == 1,
                    CanBeRepaired = GetInt(cols, "CanBeRepaired") == 1,
                    ClassFlags = BuildClassFlags(cols)
                };

                _byId[itemId] = entry;
            }
        }

        public bool TryGetById(int itemId, out ItemTableEntry entry)
        {
            return _byId.TryGetValue(itemId, out entry!);
        }

        public bool CanCharacterUse(
            int itemId,
            CharacterClass characterClass,
            int level,
            int str,
            int agi,
            int ene,
            int vit,
            int cmd)
        {
            if (!_byId.TryGetValue(itemId, out var item))
                return false;

            if (!item.SupportsClass(characterClass))
                return false;

            if (level < item.ReqLevel) return false;
            if (str < item.ReqStr) return false;
            if (agi < item.ReqAgi) return false;
            if (ene < item.ReqEne) return false;
            if (vit < item.ReqVit) return false;
            if (cmd < item.ReqCmd) return false;

            return true;
        }

        public int GetSkillIndexForItem(int itemId)
        {
            return _byId.TryGetValue(itemId, out var item) ? item.SkillIndex : 0;
        }

        private Dictionary<string, bool> BuildClassFlags(string[] cols)
        {
            return new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase)
            {
                ["DW"] = GetInt(cols, "DW") == 1,
                ["DK"] = GetInt(cols, "DK") == 1,
                ["FE"] = GetInt(cols, "FE") == 1,
                ["MG"] = GetInt(cols, "MG") == 1,
                ["DL"] = GetInt(cols, "DL") == 1,
                ["SU"] = GetInt(cols, "SU") == 1,
                ["RF"] = GetInt(cols, "RF") == 1,
                ["SL"] = GetInt(cols, "SL") == 1,
                ["IK"] = GetInt(cols, "IK") == 1
            };
        }

        private int GetInt(string[] cols, string headerName)
        {
            if (!_headerIndex.TryGetValue(headerName, out int idx))
                return 0;
            if (idx < 0 || idx >= cols.Length)
                return 0;

            string raw = cols[idx].Trim();
            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                return value;
            return 0;
        }

        private string GetString(string[] cols, string headerName)
        {
            if (!_headerIndex.TryGetValue(headerName, out int idx))
                return string.Empty;
            if (idx < 0 || idx >= cols.Length)
                return string.Empty;
            return cols[idx].Trim();
        }

        private static string[] SplitTab(string line)
        {
            return line.Split('\t');
        }
    }

    public sealed class ItemTableEntry
    {
        public int ItemId { get; set; }
        public int ItemIndex { get; set; }
        public int ItemSubGroup { get; set; }
        public int ItemSubIndex { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Type { get; set; }
        public int SkillIndex { get; set; }
        public int Slot { get; set; }
        public int ReqLevel { get; set; }
        public int ReqStr { get; set; }
        public int ReqAgi { get; set; }
        public int ReqEne { get; set; }
        public int ReqVit { get; set; }
        public int ReqCmd { get; set; }
        public bool Tradeable { get; set; }
        public bool Storeable { get; set; }
        public bool Warehouse { get; set; }
        public bool CanBeRepaired { get; set; }
        public Dictionary<string, bool> ClassFlags { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        public bool SupportsClass(CharacterClass characterClass)
        {
            string key = characterClass switch
            {
                CharacterClass.DarkWizard => "DW",
                CharacterClass.DarkKnight => "DK",
                CharacterClass.FairyElf => "FE",
                CharacterClass.MagicGladiator => "MG",
                CharacterClass.DarkLord => "DL",
                CharacterClass.Summoner => "SU",
                CharacterClass.RageFighter => "RF",
                CharacterClass.Slayer => "SL",
                CharacterClass.IllusionKnight => "IK",
                _ => string.Empty
            };

            return key.Length > 0 && ClassFlags.TryGetValue(key, out bool allowed) && allowed;
        }

        public bool IsWeaponLike()
        {
            // Legacy MU convention: low type values are generally weapon groups.
            return Type is >= 0 and <= 8;
        }
    }
}
