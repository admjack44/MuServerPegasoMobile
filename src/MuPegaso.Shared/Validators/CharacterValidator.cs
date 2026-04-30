using System;
using System.Collections.Generic;

namespace MuPegaso.Shared.Validators
{
    /// <summary>
    /// Validador de datos de personaje para mantener integridad.
    /// </summary>
    public static class CharacterValidator
    {
        private static readonly HashSet<CharacterClass> ValidClasses = new()
        {
            CharacterClass.DarkWizard,
            CharacterClass.DarkKnight,
            CharacterClass.FairyElf,
            CharacterClass.MagicGladiator,
            CharacterClass.DarkLord,
            CharacterClass.Slayer,
            CharacterClass.Summoner,
            CharacterClass.RageFighter,
            CharacterClass.IllusionKnight
        };

        private const int MinLevel = 1;
        private const int MaxLevel = 400;
        private const int MaxMasterLevel = 400;
        private const int MinNameLength = 3;
        private const int MaxNameLength = 20;

        /// <summary>
        /// Valida si una clase de personaje es válida.
        /// </summary>
        public static bool IsValidClass(CharacterClass characterClass) => ValidClasses.Contains(characterClass);

        /// <summary>
        /// Valida un nombre de personaje.
        /// </summary>
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            return name.Length >= MinNameLength && name.Length <= MaxNameLength;
        }

        /// <summary>
        /// Valida el nivel de un personaje.
        /// </summary>
        public static bool IsValidLevel(int level) => level >= MinLevel && level <= MaxLevel;

        /// <summary>
        /// Valida el nivel maestro de un personaje.
        /// </summary>
        public static bool IsValidMasterLevel(int masterLevel) => masterLevel >= 0 && masterLevel <= MaxMasterLevel;

        /// <summary>
        /// Valida las estadísticas base de un personaje.
        /// </summary>
        public static bool IsValidStats(int str, int agi, int vit, int ene)
        {
            const int minStat = 10;
            const int maxStat = 150;

            return str >= minStat && str <= maxStat &&
                   agi >= minStat && agi <= maxStat &&
                   vit >= minStat && vit <= maxStat &&
                   ene >= minStat && ene <= maxStat;
        }

        /// <summary>
        /// Valida una cantidad de Zen (moneda).
        /// </summary>
        public static bool IsValidZen(long zen) => zen >= 0 && zen <= long.MaxValue / 2;

        /// <summary>
        /// Valida una cantidad de Diamantes.
        /// </summary>
        public static bool IsValidDiamonds(int diamonds) => diamonds >= 0 && diamonds <= int.MaxValue / 2;

        /// <summary>
        /// Valida completamente un objeto CharacterData.
        /// </summary>
        public static (bool isValid, string errorMessage) ValidateCharacterData(CharacterData character)
        {
            if (character == null)
                return (false, "El personaje no puede ser nulo.");

            if (!IsValidName(character.Name))
                return (false, $"El nombre debe tener entre {MinNameLength} y {MaxNameLength} caracteres.");

            if (!IsValidClass(character.Class))
                return (false, "La clase de personaje no es válida.");

            if (!IsValidLevel(character.Level))
                return (false, $"El nivel debe estar entre {MinLevel} y {MaxLevel}.");

            if (!IsValidMasterLevel(character.MasterLevel))
                return (false, $"El nivel maestro debe estar entre 0 y {MaxMasterLevel}.");

            if (!IsValidStats(character.Str, character.Agi, character.Vit, character.Ene))
                return (false, "Las estadísticas están fuera de rango válido.");

            if (!IsValidZen(character.Zen))
                return (false, "La cantidad de Zen no es válida.");

            if (!IsValidDiamonds(character.BoundDiamonds))
                return (false, "La cantidad de Diamantes vinculados no es válida.");

            if (!IsValidDiamonds(character.UnboundDiamonds))
                return (false, "La cantidad de Diamantes libres no es válida.");

            return (true, string.Empty);
        }
    }
}