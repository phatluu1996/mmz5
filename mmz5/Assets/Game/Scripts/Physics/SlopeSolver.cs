using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// Bends a displacement so it follows slopes.
    /// Adapted from Sebastian Lague's Controller2D (MIT).
    /// </summary>
    public sealed class SlopeSolver
    {
        /// <summary>Ray origins of the character.</summary>
        readonly RaycastBox box;

        /// <summary>Steepest slope that can be walked on, in degrees.</summary>
        readonly float maxAngle;

        /// <summary>Creates a solver.</summary>
        /// <param name="box">Ray origins of the character.</param>
        /// <param name="maxAngle">Steepest slope that can be walked on, in degrees.</param>
        public SlopeSolver(RaycastBox box, float maxAngle)
        {
            this.box = box;
            this.maxAngle = maxAngle;
        }

        /// <summary>True when ground with this normal can be walked on.</summary>
        public bool IsWalkable(Vector2 normal) => AngleOf(normal) <= maxAngle;

        /// <summary>Slope of a surface in degrees; 0 is flat.</summary>
        public static float AngleOf(Vector2 normal) => Vector2.Angle(normal, Vector2.up);

        /// <summary>Redirects a horizontal move up a slope.</summary>
        public void Climb(ref Vector2 delta, float angle, ref CollisionState state)
        {
            float distance = Mathf.Abs(delta.x);
            float rise = Mathf.Sin(angle * Mathf.Deg2Rad) * distance;
            // A jump that rises faster than the slope must not be pulled back down.
            if (delta.y > rise) return;

            delta.y = rise;
            delta.x = Mathf.Cos(angle * Mathf.Deg2Rad) * distance * Mathf.Sign(delta.x);
            state.Below = true;
            state.Climbing = true;
            state.SlopeAngle = angle;
        }

        /// <summary>Redirects a move down a slope, or slides when the ground is too steep.</summary>
        public void Descend(ref Vector2 delta, ref CollisionState state)
        {
            float reach = Mathf.Abs(delta.y) + RaycastBox.Skin;
            var left = Cast(box.BottomLeft, reach);
            var right = Cast(box.BottomRight, reach);
            if ((bool)left ^ (bool)right)
            {
                SlideIfSteep(left, ref delta, ref state);
                SlideIfSteep(right, ref delta, ref state);
            }
            if (state.SlidingDown || delta.x == 0f) return;

            float direction = Mathf.Sign(delta.x);
            var hit = Cast(direction < 0f ? box.BottomRight : box.BottomLeft, Mathf.Infinity);
            if (!hit) return;

            float angle = AngleOf(hit.normal);
            if (angle == 0f || angle > maxAngle || Mathf.Sign(hit.normal.x) != direction) return;

            float distance = Mathf.Abs(delta.x);
            if (hit.distance - RaycastBox.Skin > Mathf.Tan(angle * Mathf.Deg2Rad) * distance + Mathf.Abs(delta.y)) return;

            delta.x = Mathf.Cos(angle * Mathf.Deg2Rad) * distance * direction;
            delta.y -= Mathf.Sin(angle * Mathf.Deg2Rad) * distance;
            state.Below = true;
            state.Descending = true;
            state.SlopeAngle = angle;
        }

        /// <summary>Slides along a surface that is too steep to stand on.</summary>
        void SlideIfSteep(RaycastHit2D hit, ref Vector2 delta, ref CollisionState state)
        {
            if (!hit) return;
            float angle = AngleOf(hit.normal);
            if (angle <= maxAngle) return;

            delta.x = Mathf.Sign(hit.normal.x) * (Mathf.Abs(delta.y) - hit.distance) / Mathf.Tan(angle * Mathf.Deg2Rad);
            state.SlopeAngle = angle;
            state.SlidingDown = true;
        }

        /// <summary>Casts a ray straight down at solid ground.</summary>
        static RaycastHit2D Cast(Vector2 origin, float distance) =>
            Physics2D.Raycast(origin, Vector2.down, distance, GameLayers.SolidMask);
    }
}
