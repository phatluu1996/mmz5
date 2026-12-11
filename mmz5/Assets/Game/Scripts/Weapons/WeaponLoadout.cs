using System;

namespace MMZ5
{
    /// <summary>Which weapon each of the two attack buttons uses.</summary>
    public sealed class WeaponLoadout
    {
        /// <summary>Every weapon, in the order the buttons step through them.</summary>
        static readonly WeaponKind[] Order = (WeaponKind[])Enum.GetValues(typeof(WeaponKind));

        /// <summary>Weapon on the main attack button.</summary>
        public WeaponKind Main { get; private set; } = WeaponKind.ZSaber;

        /// <summary>Weapon on the sub attack button.</summary>
        public WeaponKind Sub { get; private set; } = WeaponKind.BusterShot;

        /// <summary>Exchanges the two weapons.</summary>
        public void Swap() => (Main, Sub) = (Sub, Main);

        /// <summary>Puts the next weapon on the main button, passing over the one on the sub button.</summary>
        public void NextMain() => Main = After(Main, Sub);

        /// <summary>Puts the next weapon on the sub button, passing over the one on the main button.</summary>
        public void NextSub() => Sub = After(Sub, Main);

        /// <summary>The weapon that follows one in the order, never the one the other button holds.</summary>
        static WeaponKind After(WeaponKind current, WeaponKind taken)
        {
            int index = Array.IndexOf(Order, current);
            do index = (index + 1) % Order.Length;
            while (Order[index] == taken);
            return Order[index];
        }
    }
}
