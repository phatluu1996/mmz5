namespace MMZ5
{
    /// <summary>Recognises the same direction being tapped twice in quick succession.</summary>
    public sealed class DoubleTapDetector
    {
        /// <summary>Longest pause between taps, in seconds.</summary>
        readonly float window;

        /// <summary>Direction seen on the previous update.</summary>
        int lastDirection;

        /// <summary>Direction of the most recent tap.</summary>
        int tapDirection;

        /// <summary>Time of the most recent tap.</summary>
        float tapTime = float.NegativeInfinity;

        /// <summary>Creates a detector.</summary>
        /// <param name="window">Longest pause between taps, in seconds.</param>
        public DoubleTapDetector(float window) => this.window = window;

        /// <summary>Direction of the double tap while it is still held, else 0.</summary>
        public int HeldDirection { get; private set; }

        /// <summary>Feeds the current direction in.</summary>
        /// <param name="direction">-1, 0 or 1.</param>
        /// <param name="now">Current time in seconds.</param>
        /// <returns>True on the update that completes a double tap.</returns>
        public bool Update(int direction, float now)
        {
            bool tapped = direction != 0 && direction != lastDirection;
            lastDirection = direction;
            if (direction != HeldDirection) HeldDirection = 0;
            if (!tapped) return false;

            bool isDouble = direction == tapDirection && now - tapTime <= window;
            tapDirection = direction;
            // A completed double tap cannot also be the first half of the next one.
            tapTime = isDouble ? float.NegativeInfinity : now;
            if (isDouble) HeldDirection = direction;
            return isDouble;
        }
    }
}
