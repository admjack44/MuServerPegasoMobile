namespace MuPegaso.Shared
{
    public class BasePacket
    {
        public OpCode Code { get; set; }
        public byte[] Payload { get; set; } = Array.Empty<byte>();
    }
}