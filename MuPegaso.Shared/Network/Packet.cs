using System;
using System.IO;

namespace MuPegaso.Shared.Network
{
    public enum OpCode : byte
    {
        C_Login = 0x01, S_LoginResult = 0x02,
        C_CharacterList = 0x03, S_CharacterList = 0x04,
        C_CharacterSelect = 0x05, S_CharacterData = 0x06,
        C_Move = 0x10, S_MoveResult = 0x11,
        C_Attack = 0x12, S_AttackResult = 0x13,
        S_SyncStatus = 0x20, S_Notice = 0x21,
        S_ObjectSpawn = 0x30, S_ObjectDespawn = 0x31
    }

    public static class PacketFactory
    {
        public static byte[] Create(OpCode code, Action<BinaryWriter>? writerAction = null)
        {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);
            bw.Write((ushort)0); // Placeholder tamaño
            bw.Write((byte)code);
            writerAction?.Invoke(bw);
            long size = ms.Length;
            ms.Position = 0;
            bw.Write((ushort)size);
            return ms.ToArray();
        }
    }
}