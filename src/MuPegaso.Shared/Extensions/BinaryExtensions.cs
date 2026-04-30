using System;
using System.IO;
using System.Text;

namespace MuPegaso.Shared.Extensions
{
    /// <summary>
    /// Extensiones para BinaryReader y BinaryWriter para facilitar serialización.
    /// </summary>
    public static class BinaryExtensions
    {
        private const int MaxStringLength = 256;
        private const int MaxArraySize = 1000;

        #region String Operations

        /// <summary>
        /// Lee un string de longitud variable (preceded por length).
        /// </summary>
        public static string ReadString(this BinaryReader reader)
        {
            try
            {
                ushort length = reader.ReadUInt16();
                if (length == 0 || length > MaxStringLength)
                    return string.Empty;

                byte[] buffer = reader.ReadBytes(length);
                return Encoding.UTF8.GetString(buffer);
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Escribe un string de longitud variable.
        /// </summary>
        public static void WriteString(this BinaryWriter writer, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                writer.Write((ushort)0);
                return;
            }

            byte[] buffer = Encoding.UTF8.GetBytes(value);
            if (buffer.Length > MaxStringLength)
                buffer = new byte[MaxStringLength];

            writer.Write((ushort)buffer.Length);
            writer.Write(buffer);
        }

        #endregion

        #region CharacterData Operations

        /// <summary>
        /// Lee CharacterData completo.
        /// </summary>
        public static CharacterData? ReadCharacterData(this BinaryReader reader)
        {
            try
            {
                var character = new CharacterData
                {
                    Name = reader.ReadString(),
                    Class = (CharacterClass)reader.ReadByte(),
                    Level = reader.ReadInt32(),
                    MasterLevel = reader.ReadInt32(),
                    Str = reader.ReadInt32(),
                    Agi = reader.ReadInt32(),
                    Vit = reader.ReadInt32(),
                    Ene = reader.ReadInt32(),
                    Cmd = reader.ReadInt32(),
                    Zen = reader.ReadInt64(),
                    BoundDiamonds = reader.ReadInt32(),
                    UnboundDiamonds = reader.ReadInt32(),
                    VipLevel = reader.ReadInt32(),
                    CombatPower = reader.ReadInt32(),
                    PosX = reader.ReadInt16(),
                    PosY = reader.ReadInt16(),
                    MapId = reader.ReadInt32()
                };
                return character;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Escribe CharacterData completo.
        /// </summary>
        public static void WriteCharacterData(this BinaryWriter writer, CharacterData character)
        {
            if (character == null) return;

            writer.WriteString(character.Name);
            writer.Write((byte)character.Class);
            writer.Write(character.Level);
            writer.Write(character.MasterLevel);
            writer.Write(character.Str);
            writer.Write(character.Agi);
            writer.Write(character.Vit);
            writer.Write(character.Ene);
            writer.Write(character.Cmd);
            writer.Write(character.Zen);
            writer.Write(character.BoundDiamonds);
            writer.Write(character.UnboundDiamonds);
            writer.Write(character.VipLevel);
            writer.Write(character.CombatPower);
            writer.Write(character.PosX);
            writer.Write(character.PosY);
            writer.Write(character.MapId);
        }

        #endregion

        #region Collection Operations

        /// <summary>
        /// Lee un array de integers.
        /// </summary>
        public static int[] ReadIntArray(this BinaryReader reader)
        {
            try
            {
                int count = reader.ReadInt32();
                if (count < 0 || count > MaxArraySize) return Array.Empty<int>();

                var array = new int[count];
                for (int i = 0; i < count; i++)
                    array[i] = reader.ReadInt32();
                return array;
            }
            catch
            {
                return Array.Empty<int>();
            }
        }

        /// <summary>
        /// Escribe un array de integers.
        /// </summary>
        public static void WriteIntArray(this BinaryWriter writer, int[] array)
        {
            if (array == null || array.Length > MaxArraySize)
            {
                writer.Write(0);
                return;
            }

            writer.Write(array.Length);
            foreach (var item in array)
                writer.Write(item);
        }

        #endregion

        #region Vector/Position Operations

        /// <summary>
        /// Lee una posición 2D (X, Y).
        /// </summary>
        public static (short x, short y) ReadPosition(this BinaryReader reader)
        {
            return (reader.ReadInt16(), reader.ReadInt16());
        }

        /// <summary>
        /// Escribe una posición 2D.
        /// </summary>
        public static void WritePosition(this BinaryWriter writer, short x, short y)
        {
            writer.Write(x);
            writer.Write(y);
        }

        #endregion
    }
}