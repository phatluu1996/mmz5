namespace MMZ5
{
    /// <summary>Measures how long one attack button has been held.</summary>
    public sealed class ChargeMeter
    {
        /// <summary>Times this close to a threshold count as reaching it, so whole steps add up exactly.</summary>
        const float Slack = 0.0001f;

        /// <summary>Seconds the button has been held and counted.</summary>
        public float Held { get; private set; }

        /// <summary>The level the held time amounts to.</summary>
        /// <param name="semi">Seconds needed for half a charge.</param>
        /// <param name="full">Seconds needed for a full charge.</param>
        public ChargeLevel Level(float semi, float full) =>
            Held + Slack >= full ? ChargeLevel.Full : Held + Slack >= semi ? ChargeLevel.Semi : ChargeLevel.None;

        /// <summary>Counts one step.</summary>
        /// <param name="held">True while the button is down.</param>
        /// <param name="dt">Step length in seconds.</param>
        /// <param name="semi">Seconds needed for half a charge.</param>
        /// <param name="full">Seconds needed for a full charge.</param>
        /// <returns>The level that was let go of on this step, or none.</returns>
        public ChargeLevel Tick(bool held, float dt, float semi, float full)
        {
            if (held)
            {
                Held += dt;
                return ChargeLevel.None;
            }
            var level = Level(semi, full);
            Held = 0f;
            return level;
        }

        /// <summary>Throws away what has been gathered.</summary>
        public void Reset() => Held = 0f;
    }
}
