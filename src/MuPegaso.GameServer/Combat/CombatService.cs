using MuPegaso.GameServer.World;

namespace MuPegaso.GameServer.Combat
{
    public sealed class CombatResult
    {
        public bool Accepted { get; set; }
        public bool Hit { get; set; }
        public int Damage { get; set; }
        public bool IsCritical { get; set; }
        public bool IsExcellent { get; set; }
        public bool IsDoubleDamage { get; set; }
        public string RejectReason { get; set; } = string.Empty;
    }

    /// <summary>
    /// Server-authoritative combat validation and damage formulas.
    /// </summary>
    public sealed class CombatService
    {
        private readonly Random _rng = new();
        private const float MaxMeleeRange = 3.5f;

        public CombatResult TryProcessAttack(Player attacker, Player target, long nowUnixMs)
        {
            if (attacker == null || target == null)
                return Reject("Jugador inválido.");

            if (!ValidateRange(attacker, target))
                return Reject("Fuera de rango.");

            if (!ValidateAttackSpeed(attacker, nowUnixMs))
                return Reject("Ataque demasiado rápido.");

            if (!RollHit(attacker, target))
            {
                attacker.LastAttackUnixMs = nowUnixMs;
                return new CombatResult { Accepted = true, Hit = false, Damage = 0 };
            }

            int damage = CalculateBaseDamage(attacker, target);
            bool isCritical = RollCritical(attacker);
            bool isExcellent = RollExcellent(attacker);
            bool isDouble = RollDoubleDamage(attacker);

            if (isCritical)
                damage = (int)(damage * 1.2f) + 20;

            if (isExcellent)
                damage = (int)(damage * 1.4f) + Math.Max(20, damage / 2);

            if (isDouble)
                damage *= 2;

            damage = Math.Max(1, damage);
            target.HP = Math.Max(0, target.HP - damage);
            attacker.LastAttackUnixMs = nowUnixMs;

            return new CombatResult
            {
                Accepted = true,
                Hit = true,
                Damage = damage,
                IsCritical = isCritical,
                IsExcellent = isExcellent,
                IsDoubleDamage = isDouble
            };
        }

        private static CombatResult Reject(string reason) => new()
        {
            Accepted = false,
            Hit = false,
            RejectReason = reason
        };

        private static bool ValidateRange(Player attacker, Player target)
        {
            var dx = attacker.X - target.X;
            var dy = attacker.Y - target.Y;
            var distance = Math.Sqrt((dx * dx) + (dy * dy));
            return distance <= MaxMeleeRange;
        }

        private static bool ValidateAttackSpeed(Player attacker, long nowUnixMs)
        {
            int speed = Math.Max(10, attacker.Character.Data.AttackSpeed);
            // Mu-like conversion: higher AttackSpeed reduces interval; clamp to anti-hack floor.
            int intervalMs = Math.Clamp((int)(1000.0 / (speed / 10.0)), 120, 2000);

            if (attacker.LastAttackUnixMs <= 0)
                return true;

            return nowUnixMs - attacker.LastAttackUnixMs >= intervalMs;
        }

        private bool RollHit(Player attacker, Player target)
        {
            double attackRate = (attacker.Character.Data.Level * 5.0) + (attacker.Character.Data.Agi * 1.5);
            double defenseRate = (target.Character.Data.Level * 4.0) + (target.Character.Data.Agi * 1.2);
            double chance = attackRate / Math.Max(1.0, attackRate + defenseRate);
            chance = Math.Clamp(chance, 0.05, 0.98);
            return _rng.NextDouble() <= chance;
        }

        private int CalculateBaseDamage(Player attacker, Player target)
        {
            int attack = (attacker.Character.Data.Str / 6) +
                         (attacker.Character.Data.Level / 3) +
                         (attacker.Character.Data.Ene / 10);

            int defense = (target.Character.Data.Vit / 8) +
                          (target.Character.Data.Agi / 10);

            int spread = _rng.Next(-3, 4);
            return Math.Max(1, attack - defense + spread);
        }

        private bool RollCritical(Player attacker)
        {
            double chance = Math.Clamp(0.05 + (attacker.Character.Data.Agi / 10000.0), 0.05, 0.20);
            return _rng.NextDouble() <= chance;
        }

        private bool RollExcellent(Player attacker)
        {
            double chance = Math.Clamp(0.03 + (attacker.Character.Data.Ene / 15000.0), 0.03, 0.15);
            return _rng.NextDouble() <= chance;
        }

        private bool RollDoubleDamage(Player attacker)
        {
            double chance = Math.Clamp(0.02 + (attacker.Character.Data.AttackSpeed / 5000.0), 0.02, 0.10);
            return _rng.NextDouble() <= chance;
        }
    }
}
