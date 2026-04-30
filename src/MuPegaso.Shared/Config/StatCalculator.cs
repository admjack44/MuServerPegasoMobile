namespace MuPegaso.Shared.Config
{
    /// <summary>
    /// Calculador de estadísticas derivadas basadas en stats base.
    /// Fórmulas balanceadas estilo Mu Monarch.
    /// Considera roles de soporte y buffs correctamente.
    /// </summary>
    public static class StatCalculator
    {
        /// <summary>
        /// Calcula HP máximo basado en Vit y Nivel.
        /// </summary>
        public static int CalculateMaxHp(int vit, int level)
        {
            const int baseHp = 100;
            const double vitMultiplier = 2.5;
            const double levelMultiplier = 0.8;

            return (int)(baseHp + (vit * vitMultiplier) + (level * levelMultiplier));
        }

        /// <summary>
        /// Calcula Mana máximo basado en Ene y Nivel.
        /// </summary>
        public static int CalculateMaxMana(int ene, int level)
        {
            const int baseMana = 100;
            const double eneMultiplier = 2.2;
            const double levelMultiplier = 0.6;

            return (int)(baseMana + (ene * eneMultiplier) + (level * levelMultiplier));
        }

        /// <summary>
        /// Calcula Escudo de Mana (Mana Shield) para Dark Wizard.
        /// Reduce daño incidente en base a mana disponible.
        /// </summary>
        public static double CalculateManaShield(int ene, int level, CharacterClass characterClass)
        {
            if (characterClass != CharacterClass.DarkWizard)
                return 0.0;

            const double baseShield = 0.15; // 15% base
            const double eneBonus = 0.002;  // +0.2% por punto Ene

            double shieldPercent = baseShield + (ene * eneBonus);
            return System.Math.Min(shieldPercent, 0.40); // Máximo 40%
        }

        /// <summary>
        /// Calcula Daño Físico base.
        /// </summary>
        public static double CalculatePhysicalDamage(int str, int level)
        {
            const double strMultiplier = 0.8;
            const double levelMultiplier = 0.3;

            return (str * strMultiplier) + (level * levelMultiplier);
        }

        /// <summary>
        /// Calcula Daño Mágico base.
        /// </summary>
        public static double CalculateMagicDamage(int ene, int level)
        {
            const double eneMultiplier = 0.7;
            const double levelMultiplier = 0.35;

            return (ene * eneMultiplier) + (level * levelMultiplier);
        }

        /// <summary>
        /// Calcula Defensa Física.
        /// </summary>
        public static int CalculatePhysicalDefense(int vit, int level)
        {
            const double vitMultiplier = 0.6;
            const double levelMultiplier = 0.2;

            return (int)((vit * vitMultiplier) + (level * levelMultiplier));
        }

        /// <summary>
        /// Calcula Defensa Mágica.
        /// </summary>
        public static int CalculateMagicDefense(int ene, int level)
        {
            const double eneMultiplier = 0.5;
            const double levelMultiplier = 0.15;

            return (int)((ene * eneMultiplier) + (level * levelMultiplier));
        }

        /// <summary>
        /// Calcula Velocidad de ataque basada en Agi.
        /// </summary>
        public static double CalculateAttackSpeed(int agi)
        {
            const double baseSpeed = 1.0;
            const double agiMultiplier = 0.002;

            return baseSpeed + (agi * agiMultiplier);
        }

        /// <summary>
        /// Calcula Velocidad de movimiento basada en Agi.
        /// </summary>
        public static double CalculateMoveSpeed(int agi)
        {
            const double baseSpeed = 1.0;
            const double agiMultiplier = 0.0015;

            return baseSpeed + (agi * agiMultiplier);
        }

        /// <summary>
        /// Calcula Probabilidad de Crítico en porcentaje (0-100).
        /// </summary>
        public static double CalculateCriticalChance(int agi, CharacterClass characterClass)
        {
            double baseCritical = characterClass switch
            {
                CharacterClass.Slayer => 18.0,           // Especialista máximo en críticos
                CharacterClass.IllusionKnight => 14.0,   // DPS ágil
                CharacterClass.FairyElf => 10.0,         // Soporte ágil
                CharacterClass.MagicGladiator => 9.0,    // Híbrido
                CharacterClass.RageFighter => 7.0,       // Soporte ofensivo
                _ => 5.0                                  // Otros
            };

            return System.Math.Min(baseCritical + (agi * 0.05), 100.0);
        }

        /// <summary>
        /// Calcula Esquiva en porcentaje (0-100).
        /// </summary>
        public static double CalculateEvasion(int agi)
        {
            const double baseEvasion = 2.0;
            const double agiMultiplier = 0.08;

            return System.Math.Min(baseEvasion + (agi * agiMultiplier), 80.0);
        }

        /// <summary>
        /// Calcula efecto de buff de Fairy Elf (Daño + Defensa para party).
        /// Aumenta daño y defensa de aliados cercanos.
        /// </summary>
        public static (double damageBonus, double defenseBonus) CalculateFairyElfBuffs(int agi, int ene)
        {
            const double baseDamageBonus = 0.08;  // 8% base
            const double baseDefenseBonus = 0.10; // 10% base
            const double agiMultiplier = 0.001;
            const double eneMultiplier = 0.0008;

            double damageBonus = baseDamageBonus + (agi * agiMultiplier) + (ene * eneMultiplier);
            double defenseBonus = baseDefenseBonus + (agi * agiMultiplier) + (ene * eneMultiplier);

            return (
                System.Math.Min(damageBonus, 0.25),  // Máximo 25%
                System.Math.Min(defenseBonus, 0.30)  // Máximo 30%
            );
        }

        /// <summary>
        /// Calcula efecto de buff de Rage Fighter (Ataque + Defensa).
        /// Aumenta potencia de ataque y resistencia defensiva.
        /// </summary>
        public static (double attackBonus, double defenseBonus) CalculateRageFighterBuffs(int str, int vit)
        {
            const double baseAttackBonus = 0.12;  // 12% base
            const double baseDefenseBonus = 0.08; // 8% base
            const double strMultiplier = 0.002;
            const double vitMultiplier = 0.0015;

            double attackBonus = baseAttackBonus + (str * strMultiplier) + (vit * vitMultiplier);
            double defenseBonus = baseDefenseBonus + (str * strMultiplier) + (vit * vitMultiplier);

            return (
                System.Math.Min(attackBonus, 0.30),  // Máximo 30%
                System.Math.Min(defenseBonus, 0.25)  // Máximo 25%
            );
        }

        /// <summary>
        /// Calcula Poder de Combate (CP) considerando roles y buffs especiales.
        /// </summary>
        public static int CalculateCombatPower(CharacterData character)
        {
            int hp = CalculateMaxHp(character.Vit, character.Level);
            int mana = CalculateMaxMana(character.Ene, character.Level);
            double physicalDmg = CalculatePhysicalDamage(character.Str, character.Level);
            double magicDmg = CalculateMagicDamage(character.Ene, character.Level);
            int physicalDef = CalculatePhysicalDefense(character.Vit, character.Level);
            int magicDef = CalculateMagicDefense(character.Ene, character.Level);

            int cp = (int)(
                (hp * 0.2) +
                (mana * 0.15) +
                (physicalDmg * 2.0) +
                (magicDmg * 2.0) +
                (physicalDef * 1.2) +
                (magicDef * 1.0) +
                (character.Level * 10)
            );

            // Bonus especial para clases soporte
            if (CharacterClassConfig.IsSupport(character.Class))
            {
                double supportBonus = CharacterClassConfig.GetBuffEffectMultiplier(character.Class) - 1.0;
                cp = (int)(cp * (1.0 + supportBonus * 0.5));
            }

            return cp;
        }
    }
}