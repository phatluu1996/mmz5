using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// What a rod does to the hero's own movement: the Recoil Rod's charged thrust pushes off
    /// whatever its tip meets, and the Triple Rod bounces off an enemy struck from above.
    /// </summary>
    public sealed class RodKick
    {
        /// <summary>Layer mask of enemies.</summary>
        const int EnemyMask = 1 << GameLayers.Enemy;

        /// <summary>The hero.</summary>
        readonly PlayerController P;

        /// <summary>Creates the rod movement of a hero.</summary>
        public RodKick(PlayerController player) => P = player;

        /// <summary>Reads where the player is pointing a rod: up or down held, with or without a side.</summary>
        public RodAim ReadAim()
        {
            int y = P.Intent.MoveY;
            bool sideways = P.Intent.MoveX != 0;
            if (y > 0) return sideways ? RodAim.UpForward : RodAim.Up;
            if (y < 0) return sideways ? RodAim.DownForward : RodAim.Down;
            return RodAim.Forward;
        }

        /// <summary>The direction of an aim for a hero facing a way, as a unit vector.</summary>
        public static Vector2 Direction(RodAim aim, int facing)
        {
            switch (aim)
            {
                case RodAim.Up: return Vector2.up;
                case RodAim.Down: return Vector2.down;
                case RodAim.UpForward: return new Vector2(facing, 1f).normalized;
                case RodAim.DownForward: return new Vector2(facing, -1f).normalized;
                default: return new Vector2(facing, 0f);
            }
        }

        /// <summary>True when the tip of a rod pointed this way meets ground or an enemy.</summary>
        /// <param name="aim">Where the rod points.</param>
        /// <param name="facing">The way the thrust goes: 1 right, -1 left.</param>
        /// <param name="mask">Layers that count.</param>
        public bool TipMeets(RodAim aim, int facing, int mask)
        {
            // Measured from the middle of the body, so the reach starts at its edge.
            float half = P.Motor.Height * 0.5f;
            Vector2 middle = (Vector2)P.transform.position + Vector2.up * half;
            return Physics2D.Raycast(middle, Direction(aim, facing), half + P.Tuning.rodReach, mask).collider != null;
        }

        /// <summary>Throws the hero away from what a charged Recoil Rod thrust met, if it met anything.</summary>
        /// <param name="weapon">The rod used. Only the Recoil Rod throws.</param>
        /// <param name="aim">Where the rod points.</param>
        /// <param name="facing">The way the thrust goes; 0 for the way the hero faces.</param>
        /// <returns>True when the hero was thrown.</returns>
        public bool Recoil(WeaponKind weapon, RodAim aim, int facing = 0)
        {
            if (facing == 0) facing = P.Facing;
            if (weapon != WeaponKind.RecoilRod) return false;
            var tune = P.Tuning;
            // As in the original, the ground launches only a hero standing on it; in the air it takes an enemy.
            int mask = P.Motor.Grounded || aim != RodAim.Down ? GameLayers.SolidMask | EnemyMask : EnemyMask;
            if (aim != RodAim.Down && tune.recoilPushSpeed <= 0f) return false;
            if (!TipMeets(aim, facing, mask)) return false;
            if (aim == RodAim.Down)
            {
                P.Velocity.y = tune.recoilLaunchSpeed;
                if (P.Machine.Current != P.Air) P.Machine.Change(P.Air);
            }
            else if (aim == RodAim.Up) P.Velocity.y = -tune.recoilPushSpeed;
            else P.Velocity.x = -facing * tune.recoilPushSpeed;
            return true;
        }

        /// <summary>Bounces the hero off an enemy under a Triple Rod pointed straight down.</summary>
        /// <returns>True when the hero bounced.</returns>
        public bool Bounce()
        {
            if (P.Velocity.y > 0f || !TipMeets(RodAim.Down, P.Facing, EnemyMask)) return false;
            P.Velocity.y = P.Tuning.tripleRodBounceSpeed;
            return true;
        }
    }
}
