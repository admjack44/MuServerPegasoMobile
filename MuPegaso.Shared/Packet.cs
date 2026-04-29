using System;
using System.IO;

namespace MuPegaso.Shared
{
    /// <summary>
    /// Estructura base para serialización de paquetes.
    /// Compatible con protocolo Mu Monarch.
    /// </summary>
    public class Packet
    {
        public OpCode OpCode { get; set; }
        public byte[] Data { get; set; }

        public Packet() { }
        public Packet(OpCode opCode, byte[] data = null)
        {
            OpCode = opCode;
            Data = data ?? Array.Empty<byte>();
        }

        /// <summary>
        /// Serializa el paquete a bytes.
        /// Formato: [Size:2bytes][OpCode:1byte][Data:variable]
        /// </summary>
        public byte[] Serialize()
        {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);
            
            bw.Write((ushort)0); // Placeholder para tamaño
            bw.Write((byte)OpCode);
            if (Data.Length > 0)
                bw.Write(Data);
            
            ms.Position = 0;
            new BinaryWriter(ms).Write((ushort)ms.Length);
            return ms.ToArray();
        }

        /// <summary>
        /// Deserializa un paquete desde bytes.
        /// </summary>
        public static Packet Deserialize(byte[] data)
        {
            if (data == null || data.Length < 3) return null;

            try
            {
                using var ms = new MemoryStream(data);
                using var br = new BinaryReader(ms);

                ushort size = br.ReadUInt16();
                byte opCodeByte = br.ReadByte();

                if (!Enum.TryParse<OpCode>(opCodeByte.ToString(), out var opCode))
                    return null;

                byte[] payloadData = new byte[size - 3];
                if (payloadData.Length > 0)
                    br.Read(payloadData, 0, payloadData.Length);

                return new Packet(opCode, payloadData);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Convierte el paquete a string legible para debug.
        /// </summary>
        public override string ToString()
        {
            return $"Packet [OpCode={OpCode}, DataLength={Data.Length}]";
        }
    }
}