namespace MMZ5
{
    /// <summary>Sides of a fight. Nobody hurts their own side.</summary>
    public enum Team { Player, Enemy }

    /// <summary>Immutable description of a single hit.</summary>
    public readonly struct DamageInfo
    {
        /// <summary>Health removed by the hit.</summary>
        public readonly int Amount;

        /// <summary>Horizontal direction of the hit: -1 or 1.</summary>
        public readonly int Direction;

        /// <summary>Side that dealt the hit.</summary>
        public readonly Team Source;

        /// <summary>Creates a hit.</summary>
        public DamageInfo(int amount, int direction, Team source)
        {
            Amount = amount;
            Direction = direction;
            Source = source;
        }
    }

    /// <summary>Anything that can be hurt.</summary>
    public interface IDamageable
    {
        /// <summary>Applies a hit.</summary>
        /// <returns>True when the hit was accepted.</returns>
        bool TakeDamage(DamageInfo info);
    }
}
