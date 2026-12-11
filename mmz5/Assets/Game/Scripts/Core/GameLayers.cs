namespace MMZ5
{
    /// <summary>Single source of truth for the project's physics layers.</summary>
    public static class GameLayers
    {
        /// <summary>Solid level geometry.</summary>
        public const int Ground = 6;

        /// <summary>Platforms that can be jumped through from below.</summary>
        public const int OneWay = 7;

        /// <summary>The playable hero.</summary>
        public const int Player = 8;

        /// <summary>Anything hostile to the hero.</summary>
        public const int Enemy = 9;

        /// <summary>Mask matching <see cref="Ground"/>.</summary>
        public const int SolidMask = 1 << Ground;

        /// <summary>Mask matching <see cref="OneWay"/>.</summary>
        public const int OneWayMask = 1 << OneWay;
    }
}
