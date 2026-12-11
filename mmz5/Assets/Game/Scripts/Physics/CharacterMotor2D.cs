using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// Moves a character with raycasts: walls, ceilings, slopes and one-way platforms.
    /// Adapted from Sebastian Lague's Controller2D (MIT).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class CharacterMotor2D : MonoBehaviour, ICharacterMotor, IPlatformPassenger
    {
        /// <summary>Reach of the checks for nearby walls and floors.</summary>
        const float NearDistance = 0.06f;

        [Tooltip("Steepest slope that can be walked on, in degrees.")]
        [SerializeField, Range(0f, 89f)] float maxSlopeAngle = 60f;

        /// <summary>Ray origins.</summary>
        readonly RaycastBox box = new RaycastBox();

        /// <summary>Contacts of the last move.</summary>
        CollisionState state;

        /// <summary>Collision box, looked up on first use.</summary>
        BoxCollider2D body;

        /// <summary>Slope handling, created on first use.</summary>
        SlopeSolver slopes;

        /// <inheritdoc/>
        public bool Grounded => state.Below && !state.SlidingDown;

        /// <inheritdoc/>
        public bool HitCeiling => state.Above;

        /// <inheritdoc/>
        public int WallSide => state.Right ? 1 : state.Left ? -1 : 0;

        /// <inheritdoc/>
        public bool IgnoreOneWay { get; set; }

        /// <inheritdoc/>
        public bool OnOneWay
        {
            get
            {
                RefreshOrigins();
                return CastDown(GameLayers.OneWayMask) && !CastDown(GameLayers.SolidMask);
            }
        }

        /// <inheritdoc/>
        public float Height
        {
            get
            {
                RefreshOrigins();
                return body.size.y;
            }
            set
            {
                RefreshOrigins();
                body.size = new Vector2(body.size.x, value);
                body.offset = new Vector2(body.offset.x, value * 0.5f);
            }
        }

        /// <inheritdoc/>
        public bool HasRoomFor(float height)
        {
            RefreshOrigins();
            float extra = height - body.size.y;
            if (extra <= 0f) return true;
            for (int i = 0; i < box.ColumnCount; i++)
                if (Cast(box.TopLeft + Vector2.right * box.ColumnSpacing * i, Vector2.up, extra + RaycastBox.Skin, GameLayers.SolidMask)) return false;
            return true;
        }

        /// <inheritdoc/>
        public void Move(Vector2 delta)
        {
            RefreshOrigins();
            bool wasGrounded = Grounded;
            state.Begin(delta);
            bool goingUp = delta.y > 0f;

            if (delta.y < 0f) slopes.Descend(ref delta, ref state);
            CollideSideways(ref delta);
            if (delta.y != 0f) CollideVertically(ref delta);
            if (state.Climbing) CatchSlopeChange(ref delta);
            if (wasGrounded && !goingUp && !state.Below) SnapToGround(ref delta);

            transform.position += (Vector3)delta;
        }

        /// <inheritdoc/>
        public void Ride(Vector2 delta, bool standing)
        {
            Move(delta);
            if (standing) state.Below = true;
        }

        /// <inheritdoc/>
        public bool TouchingWall(int side) => WallWithin(side, NearDistance);

        /// <inheritdoc/>
        public bool WallWithin(int side, float distance)
        {
            RefreshOrigins();
            var corner = side < 0 ? box.BottomLeft : box.BottomRight;
            for (int i = 0; i < box.RowCount; i++)
            {
                var hit = Cast(corner + Vector2.up * box.RowSpacing * i, Vector2.right * side, distance, GameLayers.SolidMask);
                if (hit && !slopes.IsWalkable(hit.normal)) return true;
            }
            return false;
        }

        /// <summary>Stops sideways movement at walls and starts climbing slopes.</summary>
        void CollideSideways(ref Vector2 delta)
        {
            int direction = state.Direction;
            float reach = Mathf.Max(Mathf.Abs(delta.x), RaycastBox.Skin) + RaycastBox.Skin;
            var corner = direction < 0 ? box.BottomLeft : box.BottomRight;

            for (int i = 0; i < box.RowCount; i++)
            {
                var hit = Cast(corner + Vector2.up * box.RowSpacing * i, Vector2.right * direction, reach, GameLayers.SolidMask);
                if (!hit || hit.distance == 0f) continue;

                float angle = SlopeSolver.AngleOf(hit.normal);
                if (slopes.IsWalkable(hit.normal))
                {
                    // A walkable slope is never a wall, or standing still beside one would push the character uphill.
                    if (i == 0 && delta.x != 0f) StartClimbing(ref delta, hit, angle);
                    continue;
                }

                delta.x = (hit.distance - RaycastBox.Skin) * direction;
                reach = hit.distance;
                // Blocked halfway up a slope: rise only as far as the shortened move allows.
                if (state.Climbing) delta.y = Mathf.Tan(state.SlopeAngle * Mathf.Deg2Rad) * Mathf.Abs(delta.x);
                state.Left = direction < 0;
                state.Right = direction > 0;
            }
        }

        /// <summary>Walks to the foot of a slope, then up it.</summary>
        void StartClimbing(ref Vector2 delta, RaycastHit2D hit, float angle)
        {
            if (state.Descending)
            {
                // Meeting a slope at the bottom of another: undo the descent.
                state.Descending = false;
                delta = state.Requested;
            }
            float gap = angle == state.PreviousSlopeAngle ? 0f : hit.distance - RaycastBox.Skin;
            delta.x -= gap * state.Direction;
            slopes.Climb(ref delta, angle, ref state);
            delta.x += gap * state.Direction;
        }

        /// <summary>Stops vertical movement at floors, ceilings and one-way platforms.</summary>
        void CollideVertically(ref Vector2 delta)
        {
            int direction = delta.y < 0f ? -1 : 1;
            float reach = Mathf.Abs(delta.y) + RaycastBox.Skin;
            var corner = direction < 0 ? box.BottomLeft : box.TopLeft;

            for (int i = 0; i < box.ColumnCount; i++)
            {
                var origin = corner + Vector2.right * (box.ColumnSpacing * i + delta.x);
                var hit = Cast(origin, Vector2.up * direction, reach, GameLayers.SolidMask);
                if (direction < 0 && !IgnoreOneWay)
                {
                    var platform = Cast(origin, Vector2.down, reach, GameLayers.OneWayMask);
                    // Distance 0 means the ray started inside, so it is being jumped through.
                    if (platform && platform.distance > 0f && (!hit || platform.distance < hit.distance)) hit = platform;
                }
                if (!hit) continue;

                delta.y = (hit.distance - RaycastBox.Skin) * direction;
                reach = hit.distance;
                if (state.Climbing && direction > 0)
                    delta.x = delta.y / Mathf.Tan(state.SlopeAngle * Mathf.Deg2Rad) * Mathf.Sign(delta.x);
                state.Below |= direction < 0;
                state.Above |= direction > 0;
            }
        }

        /// <summary>Avoids sinking in when one slope turns into a steeper one.</summary>
        void CatchSlopeChange(ref Vector2 delta)
        {
            int direction = state.Direction;
            var corner = direction < 0 ? box.BottomLeft : box.BottomRight;
            var hit = Cast(corner + Vector2.up * delta.y, Vector2.right * direction, Mathf.Abs(delta.x) + RaycastBox.Skin, GameLayers.SolidMask);
            if (!hit) return;

            float angle = SlopeSolver.AngleOf(hit.normal);
            if (Mathf.Approximately(angle, state.SlopeAngle)) return;
            delta.x = (hit.distance - RaycastBox.Skin) * direction;
            state.SlopeAngle = angle;
        }

        /// <summary>Keeps the character on the ground when it walks over the crest of a slope.</summary>
        /// <remarks>Only reaches as far as a walkable slope could drop in one move, so ledges are still fallen from.</remarks>
        void SnapToGround(ref Vector2 delta)
        {
            float reach = Mathf.Abs(delta.x) * Mathf.Tan(maxSlopeAngle * Mathf.Deg2Rad) + RaycastBox.Skin;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < box.ColumnCount; i++)
            {
                var origin = box.BottomLeft + delta + Vector2.right * box.ColumnSpacing * i;
                var hit = Cast(origin, Vector2.down, reach, GameLayers.SolidMask);
                if (hit && hit.distance > 0f && slopes.IsWalkable(hit.normal)) nearest = Mathf.Min(nearest, hit.distance);
            }
            if (float.IsPositiveInfinity(nearest)) return;
            delta.y -= nearest - RaycastBox.Skin;
            state.Below = true;
        }

        /// <summary>True when something in the mask is just below the feet.</summary>
        bool CastDown(int mask)
        {
            for (int i = 0; i < box.ColumnCount; i++)
                if (Cast(box.BottomLeft + Vector2.right * box.ColumnSpacing * i, Vector2.down, NearDistance, mask)) return true;
            return false;
        }

        /// <summary>Brings the ray origins up to date with the character's position.</summary>
        void RefreshOrigins()
        {
            if (body == null)
            {
                body = GetComponent<BoxCollider2D>();
                slopes = new SlopeSolver(box, maxSlopeAngle);
            }
            box.Update(body);
        }

        /// <summary>Casts one ray.</summary>
        static RaycastHit2D Cast(Vector2 origin, Vector2 direction, float distance, int mask) =>
            Physics2D.Raycast(origin, direction, distance, mask);
    }
}
