using System.Collections.Generic;
using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// Travels back and forth between points, carrying and pushing passengers.
    /// Adapted from Sebastian Lague's PlatformController (MIT).
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class MovingPlatform : MonoBehaviour
    {
        /// <summary>Layers that can be carried.</summary>
        const int PassengerMask = 1 << GameLayers.Player;

        [Tooltip("Points to visit, relative to where the platform starts.")]
        [SerializeField] Vector2[] waypoints = { Vector2.zero, Vector2.right * 4f };

        [Tooltip("Travelling speed in units per second.")]
        [SerializeField, Min(0f)] float speed = 3f;

        [Tooltip("Seconds to wait at each point.")]
        [SerializeField, Min(0f)] float waitTime = 0.5f;

        /// <summary>Ray origins.</summary>
        readonly RaycastBox box = new RaycastBox();

        /// <summary>Passengers found this step, so none is moved twice.</summary>
        readonly Dictionary<IPlatformPassenger, Passage> passages = new Dictionary<IPlatformPassenger, Passage>();

        /// <summary>Collision box.</summary>
        BoxCollider2D body;

        /// <summary>Where the platform started.</summary>
        Vector2 home;

        /// <summary>Index of the point being approached.</summary>
        int target = 1;

        /// <summary>1 when travelling forward through the points, -1 when returning.</summary>
        int order = 1;

        /// <summary>Seconds left to wait.</summary>
        float wait;

        /// <summary>How one passenger is affected by this step.</summary>
        readonly struct Passage
        {
            /// <summary>Displacement of the passenger.</summary>
            public readonly Vector2 Delta;

            /// <summary>True when it stands on the platform.</summary>
            public readonly bool Standing;

            /// <summary>True when it must move out of the way before the platform does.</summary>
            public readonly bool First;

            /// <summary>Creates a passage.</summary>
            public Passage(Vector2 delta, bool standing, bool first)
            {
                Delta = delta;
                Standing = standing;
                First = first;
            }
        }

        void Awake() => Initialize();

        void FixedUpdate() => Step(Time.fixedDeltaTime);

        /// <summary>Supplies data when the platform is built from code.</summary>
        public void Configure(float newSpeed, float newWait, params Vector2[] points)
        {
            speed = newSpeed;
            waitTime = newWait;
            waypoints = points;
        }

        /// <summary>Remembers the starting position.</summary>
        public void Initialize()
        {
            body = GetComponent<BoxCollider2D>();
            home = transform.position;
        }

        /// <summary>Advances the platform and its passengers by one step.</summary>
        /// <param name="dt">Step length in seconds.</param>
        public void Step(float dt)
        {
            var delta = NextDelta(dt);
            if (delta == Vector2.zero) return;

            box.Update(body);
            FindPassengers(delta);
            MovePassengers(true);
            transform.position += (Vector3)delta;
            Physics2D.SyncTransforms();
            MovePassengers(false);
        }

        /// <summary>Works out the displacement for this step.</summary>
        Vector2 NextDelta(float dt)
        {
            if (waypoints.Length < 2) return Vector2.zero;
            if (wait > 0f) { wait -= dt; return Vector2.zero; }

            Vector2 from = transform.position, goal = home + waypoints[target];
            var to = Vector2.MoveTowards(from, goal, speed * dt);
            if (to == goal)
            {
                wait = waitTime;
                if (target + order < 0 || target + order >= waypoints.Length) order = -order;
                target += order;
            }
            return to - from;
        }

        /// <summary>Finds everything standing on, above or beside the platform.</summary>
        void FindPassengers(Vector2 delta)
        {
            passages.Clear();
            float skin = RaycastBox.Skin;

            // Pushed up or down.
            if (delta.y != 0f)
            {
                int direction = delta.y > 0f ? 1 : -1;
                var corner = direction > 0 ? box.TopLeft : box.BottomLeft;
                for (int i = 0; i < box.ColumnCount; i++)
                {
                    var hit = Cast(corner + Vector2.right * box.ColumnSpacing * i, Vector2.up * direction, Mathf.Abs(delta.y) + skin);
                    if (hit) Add(hit, new Vector2(direction > 0 ? delta.x : 0f, delta.y - (hit.distance - skin) * direction), direction > 0, true);
                }
            }

            // Pushed sideways. One-way platforms can be walked through instead.
            if (delta.x != 0f && gameObject.layer != GameLayers.OneWay)
            {
                int direction = delta.x > 0f ? 1 : -1;
                var corner = direction > 0 ? box.BottomRight : box.BottomLeft;
                for (int i = 0; i < box.RowCount; i++)
                {
                    var hit = Cast(corner + Vector2.up * box.RowSpacing * i, Vector2.right * direction, Mathf.Abs(delta.x) + skin);
                    if (hit) Add(hit, new Vector2(delta.x - (hit.distance - skin) * direction, -skin), false, true);
                }
            }

            // Carried along while standing on top.
            if (delta.y < 0f || (delta.y == 0f && delta.x != 0f))
            {
                for (int i = 0; i < box.ColumnCount; i++)
                {
                    var hit = Cast(box.TopLeft + Vector2.right * box.ColumnSpacing * i, Vector2.up, skin * 2f);
                    if (hit) Add(hit, delta, true, false);
                }
            }
        }

        /// <summary>Records a passenger, unless it was already found.</summary>
        void Add(RaycastHit2D hit, Vector2 delta, bool standing, bool first)
        {
            if (hit.distance == 0f) return;
            var passenger = hit.collider.GetComponentInParent<IPlatformPassenger>();
            if (passenger != null && !passages.ContainsKey(passenger))
                passages.Add(passenger, new Passage(delta, standing, first));
        }

        /// <summary>Moves the passengers that go before, or after, the platform.</summary>
        void MovePassengers(bool first)
        {
            foreach (var pair in passages)
                if (pair.Value.First == first) pair.Key.Ride(pair.Value.Delta, pair.Value.Standing);
        }

        /// <summary>Casts one ray at passengers.</summary>
        static RaycastHit2D Cast(Vector2 origin, Vector2 direction, float distance) =>
            Physics2D.Raycast(origin, direction, distance, PassengerMask);

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Vector2 origin = Application.isPlaying ? home : (Vector2)transform.position;
            foreach (var point in waypoints) Gizmos.DrawWireSphere(origin + point, 0.25f);
        }
    }
}
