namespace MuPegaso.Shared.Database
{
    [System.Flags]
    public enum CharacterDirtyFields
    {
        None = 0,
        Zen = 1 << 0,
        Experience = 1 << 1,
        Inventory = 1 << 2
    }

    public sealed class CharacterDirtyPatch
    {
        public string Name { get; set; } = string.Empty;
        public CharacterDirtyFields DirtyFields { get; set; }
        public long Zen { get; set; }
        public long Experience { get; set; }
        public string Inventory { get; set; } = string.Empty;
    }
}
