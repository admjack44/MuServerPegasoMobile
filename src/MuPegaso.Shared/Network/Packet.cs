using System;
using System.IO;

namespace MuPegaso.Shared.Network
{
    public enum OpCode : byte
    {
        // Canonical request/response names (shared by client/server)
        LoginRequest = 0x01,
        LoginResponse = 0x02,
        CharacterListRequest = 0x03,
        CharacterListResponse = 0x04,
        CharacterSelectRequest = 0x05,
        CharacterDataResponse = 0x06,

        PlayerMove = 0x10,
        PlayerMoveResult = 0x11,
        SkillCast = 0x12,
        DamageUpdate = 0x13,
        PlayerTeleport = 0x14,

        SyncStatus = 0x20,
        UpdateStats = SyncStatus,
        Notice = 0x21,
        ObjectSpawn = 0x30,
        ObjectDespawn = 0x31,
        PickObject = 0x32,
        SkillSlotsUpdate = 0x40,
        SkillSlotsSave = 0x41,
        SaveSkillKeybind = 0x42,
        EquipItemRequest = 0x43,
        EquipItemResult = 0x44,

        // Legacy aliases for backward compatibility
        C_Login = LoginRequest,
        S_LoginResult = LoginResponse,
        C_CharacterList = CharacterListRequest,
        S_CharacterList = CharacterListResponse,
        C_CharacterSelect = CharacterSelectRequest,
        S_CharacterData = CharacterDataResponse,
        C_Move = PlayerMove,
        S_MoveResult = PlayerMoveResult,
        C_Attack = SkillCast,
        S_AttackResult = DamageUpdate,
        S_SyncStatus = SyncStatus,
        S_UpdateStats = UpdateStats,
        S_Notice = Notice,
        S_ObjectSpawn = ObjectSpawn,
        S_ObjectDespawn = ObjectDespawn,
        C_PickObject = PickObject,
        S_SkillSlotsUpdate = SkillSlotsUpdate,
        C_SkillSlotsSave = SkillSlotsSave,
        C_SaveSkillKeybind = SaveSkillKeybind,
        C_EquipItem = EquipItemRequest,
        S_EquipItemResult = EquipItemResult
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