using System.IO;

namespace MuPegaso.Shared
{
    public static class PacketWriter
    {
        // Crea un paquete básico: [OpCode (1 byte)] + [Payload]
        public static byte[] Create(OpCode code, byte[]? payload = null)
        {
            using var ms = new MemoryStream();
            using var writer = new BinaryWriter(ms);

            writer.Write((byte)code); // Primer byte siempre es el comando

            if (payload != null)
            {
                writer.Write(payload);
            }

            return ms.ToArray();
        }

        // Paquete de ejemplo: Mensaje de bienvenida (Chat)
        public static byte[] CreateChatPacket(string sender, string message)
        {
            using var ms = new MemoryStream();
            using var writer = new BinaryWriter(ms);

            writer.Write((byte)OpCode.Chat);
            writer.Write(sender);   // BinaryWriter escribe la longitud + el texto
            writer.Write(message);

            return ms.ToArray();
        }
    }
}