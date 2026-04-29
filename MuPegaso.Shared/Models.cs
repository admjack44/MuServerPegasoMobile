using System;
using System.IO;

namespace MuPegaso.Shared
{
    public enum CharacterClass : byte 
    { 
        DarkWizard = 0,      // DW ✓
        DarkKnight = 16,     // DK ✓
        FairyElf = 32,       // Elf ✓
        MagicGladiator = 48, // MG
        DarkLord = 64,       // DL ✓
        Slayer = 80,         // SL
        Summoner = 96,       // SM
        RageFighter = 112,   // RG
        IllusionKnight = 128 // IK
    }

    public class CharacterData
    {
        public string Name { get; set; } = "";
        public CharacterClass Class { get; set; }
        public int Level { get; set; }
        public int MasterLevel { get; set; }

        // Stats Base
        public int Str { get; set; }
        public int Agi { get; set; }
        public int Vit { get; set; }
        public int Ene { get; set; }
        public int Cmd { get; set; } // Comando DL

        // Economía Estilo Monarch/Immortal
        public long Zen { get; set; }             // Moneda básica
        public int BoundDiamonds { get; set; }    // Diamantes de eventos
        public int UnboundDiamonds { get; set; }  // Diamantes de recarga (Trade)

        // Progreso
        public int VipLevel { get; set; }
        public int CombatPower { get; set; }      // El famoso CP

        // Ubicación
        public short PosX { get; set; }
        public short PosY { get; set; }
        public int MapId { get; set; }
    }

    public enum OpCode : byte
    {
        C_CharacterSelect = 0x05, S_CharacterData = 0x06,
        C_Move = 0x10, S_MoveResult = 0x11,
        S_SyncCurrencies = 0x20, // Sincroniza Zen/Diamantes
        S_UpdateCP = 0x21,       // Sincroniza Poder de Combate
        S_Notice = 0x30
    }

    public static class PacketFactory
    {
        public static byte[] Create(OpCode code, Action<BinaryWriter>? writerAction = null)
        {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);
            bw.Write((ushort)0); // Size Placeholder
            bw.Write((byte)code);
            writerAction?.Invoke(bw);
            ms.Position = 0;
            new BinaryWriter(ms).Write((ushort)ms.Length);
            return ms.ToArray();
        }
    }
}