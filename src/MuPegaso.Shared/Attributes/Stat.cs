namespace MuPegaso.Shared.Attributes
{
    public class Stat
    {
        public float BaseValue { get; set; }
        public float Modifier { get; set; } // Para items/buffs
        public float CurrentValue { get; set; }

        public float MaxValue => BaseValue + Modifier;

        public Stat(float value)
        {
            BaseValue = value;
            CurrentValue = value;
        }

        public void Regenerate(float amount)
        {
            CurrentValue = Math.Min(CurrentValue + amount, MaxValue);
        }
    }
}