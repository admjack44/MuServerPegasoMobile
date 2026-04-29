namespace MuPegaso.Shared
{
    // Enumeración para identificar qué tipo de mensaje estamos enviando
    public enum OpCode : byte
    {
        LoginRequest = 0x01,
        CharacterList = 0x02,
        CharacterSelect = 0x03,
        Movement = 0x10,
        Attack = 0x11,
        Chat = 0x20,
        SyncData = 0xFE,
        Error = 0xFF
    }
}