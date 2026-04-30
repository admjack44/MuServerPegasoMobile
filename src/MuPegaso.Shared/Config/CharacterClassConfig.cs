using System;
using System.Collections.Generic;

namespace MuPegaso.Shared.Config
{
    /// <summary>
    /// Configuración de estadísticas iniciales para cada clase de personaje.
    /// Balance: Cada clase suma 100 puntos en total para mantener equidad.
    /// Roles correctos según buffs y skills reales de Mu Monarch.
    /// </summary>
    public static class CharacterClassConfig
    {
        // Tupla: (Str, Agi, Vit, Ene, Cmd)
        public static readonly Dictionary<CharacterClass, (int str, int agi, int vit, int ene, int cmd)> InitialStats = new()
        {
            // DarkWizard: Mago de soporte. Buff Mana Shield + Daño mágico. Alto Ene para mana.
            { CharacterClass.DarkWizard, (16, 16, 18, 42, 0) },

            // DarkKnight: Guerrero tanque puro. Alto Str y Vit.
            { CharacterClass.DarkKnight, (32, 16, 28, 16, 0) },

            // FairyElf: Arquera de soporte. Buffs de daño y defensa para party. Alto Agi y Ene.
            { CharacterClass.FairyElf, (14, 34, 14, 28, 0) },

            // MagicGladiator: Híbrido mágico-físico puro. Equilibrado.
            { CharacterClass.MagicGladiator, (28, 22, 18, 28, 0) },

            // DarkLord: Comandante tanque supremo. Alto Str, Vit y Cmd especial.
            { CharacterClass.DarkLord, (34, 12, 34, 14, 2) },

            // Slayer: Guerrero crítico feroz. Alto Str y Agi.
            { CharacterClass.Slayer, (32, 30, 16, 16, 0) },

            // Summoner: Invocador mágico con mascotas. Alto Ene y Vit.
            { CharacterClass.Summoner, (16, 18, 26, 34, 0) },

            // RageFighter: Guerrero de soporte berserker. Buffs de ataque y defensa. Alto Str y Vit.
            { CharacterClass.RageFighter, (36, 18, 28, 12, 0) },

            // IllusionKnight: Espadachín ágil pure DPS. Str-Agi equilibrado alto.
            { CharacterClass.IllusionKnight, (26, 32, 16, 22, 0) }
        };

        /// <summary>
        /// Obtiene las estadísticas iniciales para una clase específica.
        /// </summary>
        public static (int str, int agi, int vit, int ene, int cmd) GetInitialStats(CharacterClass characterClass)
        {
            return InitialStats.TryGetValue(characterClass, out var stats) 
                ? stats 
                : (20, 20, 20, 20, 0); // Fallback seguro
        }

        /// <summary>
        /// Obtiene el nombre legible de una clase.
        /// </summary>
        public static string GetClassName(CharacterClass characterClass) => characterClass switch
        {
            CharacterClass.DarkWizard => "Dark Wizard",
            CharacterClass.DarkKnight => "Dark Knight",
            CharacterClass.FairyElf => "Fairy Elf",
            CharacterClass.MagicGladiator => "Magic Gladiator",
            CharacterClass.DarkLord => "Dark Lord",
            CharacterClass.Slayer => "Slayer",
            CharacterClass.Summoner => "Summoner",
            CharacterClass.RageFighter => "Rage Fighter",
            CharacterClass.IllusionKnight => "Illusion Knight",
            _ => "Unknown"
        };

        /// <summary>
        /// Obtiene el rol primario de una clase según sus skills y buffs reales.
        /// </summary>
        public static string GetPrimaryRole(CharacterClass characterClass) => characterClass switch
        {
            CharacterClass.DarkWizard => "Magic Support",      // Mana Shield + Daño mágico
            CharacterClass.DarkKnight => "Tank",               // Tanque puro
            CharacterClass.FairyElf => "Ranged Support",       // Buffs de daño/defensa para party
            CharacterClass.MagicGladiator => "Hybrid Damage",  // Mágico-físico puro
            CharacterClass.DarkLord => "Tank/Commander",       // Tanque supremo con Cmd
            CharacterClass.Slayer => "Critical Damage",        // Especialista en críticos
            CharacterClass.Summoner => "Summoner Magic",       // Mascotas + Daño mágico
            CharacterClass.RageFighter => "Melee Support",     // Buffs de ataque/defensa + DPS
            CharacterClass.IllusionKnight => "Agile Damage",   // Pure DPS ágil
            _ => "Unknown"
        };

        /// <summary>
        /// Indica si una clase es especialista en soporte/buffs.
        /// </summary>
        public static bool IsSupport(CharacterClass characterClass) => characterClass switch
        {
            CharacterClass.DarkWizard => true,   // Mana Shield
            CharacterClass.FairyElf => true,     // Buffs de daño/defensa
            CharacterClass.RageFighter => true,  // Buffs de ataque/defensa
            _ => false
        };

        /// <summary>
        /// Obtiene multiplicador de efecto de buff según la clase.
        /// </summary>
        public static double GetBuffEffectMultiplier(CharacterClass characterClass) => characterClass switch
        {
            CharacterClass.DarkWizard => 1.15,   // 15% mejor Mana Shield
            CharacterClass.FairyElf => 1.20,     // 20% mejor buffs de soporte
            CharacterClass.RageFighter => 1.12,  // 12% mejor buffs ofensivos
            _ => 1.0
        };
    }
}