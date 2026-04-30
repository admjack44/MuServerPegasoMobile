namespace MuPegaso.Shared.Network
{
    public class BasePacket
    {
        public OpCode Code { get; set; }
        public byte[] Payload { get; set; } = Array.Empty<byte>();

        public static BasePacket FromRaw(byte[] raw)
        {
            if (raw == null || raw.Length == 0)
                throw new ArgumentException("Raw packet is empty.", nameof(raw));

            var payload = new byte[raw.Length - 1];
            if (payload.Length > 0)
                Buffer.BlockCopy(raw, 1, payload, 0, payload.Length);

            return new BasePacket
            {
                Code = (OpCode)raw[0],
                Payload = payload
            };
        }
    }
}