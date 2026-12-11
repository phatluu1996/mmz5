namespace MMZ5
{
    /// <summary>A weapon the hero can carry.</summary>
    public enum WeaponKind
    {
        /// <summary>The sword.</summary>
        ZSaber,
        /// <summary>The gun.</summary>
        BusterShot,

        /// <summary>The spear that reaches further with every thrust.</summary>
        TripleRod,

        /// <summary>The pair of short rods whose charged thrust throws the hero back.</summary>
        RecoilRod,
    }

    /// <summary>Where a rod is pointed.</summary>
    public enum RodAim
    {
        /// <summary>Straight ahead.</summary>
        Forward,

        /// <summary>Ahead and up.</summary>
        UpForward,

        /// <summary>Straight up.</summary>
        Up,

        /// <summary>Ahead and down.</summary>
        DownForward,

        /// <summary>Straight down.</summary>
        Down,
    }

    /// <summary>How much power a held attack button has gathered.</summary>
    public enum ChargeLevel
    {
        /// <summary>Not enough for anything special.</summary>
        None,
        /// <summary>Half charged.</summary>
        Semi,
        /// <summary>Fully charged.</summary>
        Full,
    }

    /// <summary>What the hero's body is doing, as far as picking a weapon animation goes.</summary>
    public enum Posture
    {
        /// <summary>Busy with something that allows no weapon.</summary>
        None,
        /// <summary>Standing still.</summary>
        Stand,
        /// <summary>Running.</summary>
        Run,
        /// <summary>Crouching.</summary>
        Crouch,
        /// <summary>Dashing on the ground.</summary>
        Dash,
        /// <summary>In the air, moving up.</summary>
        Rise,
        /// <summary>In the air, moving down.</summary>
        Fall,
        /// <summary>Sliding down a wall.</summary>
        Wall,
        /// <summary>Holding on to a ladder.</summary>
        Ladder,
    }
}
