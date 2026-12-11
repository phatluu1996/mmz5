using UnityEngine;

namespace MMZ5
{
    /// <summary>Streaks of light that run along the lines of a <see cref="ParallaxGrid"/>.</summary>
    /// <remarks>Each streak lives in the grid's pattern space, so it stays on its line however the grid slides.</remarks>
    [DefaultExecutionOrder(ParallaxGrid.ExecutionOrder + 10)]
    public sealed class GridPulses : MonoBehaviour
    {
        /// <summary>One streak.</summary>
        struct Pulse
        {
            /// <summary>Draws the streak.</summary>
            public SpriteRenderer Body;

            /// <summary>Where the head is, in the grid's pattern space.</summary>
            public Vector2 Position;

            /// <summary>True when it runs upward, false when it runs to the right.</summary>
            public bool Vertical;

            /// <summary>Units per second.</summary>
            public float Speed;
        }

        [Tooltip("The grid whose lines the streaks follow.")]
        [SerializeField] ParallaxGrid grid;

        [Tooltip("A horizontal streak whose pivot is its bright end, on the right.")]
        [SerializeField] Sprite streak;

        [Tooltip("Tint of the streaks.")]
        [SerializeField] Color color = Color.white;

        [Tooltip("How many streaks run at once.")]
        [Min(0)]
        [SerializeField] int count = 7;

        [Tooltip("Slowest and fastest streak, in units per second.")]
        [SerializeField] Vector2 speedRange = new Vector2(3.75f, 8f);

        [Tooltip("Seed of the random choices, so the pattern is the same every run.")]
        [SerializeField] int seed = 7;

        /// <summary>The streaks running.</summary>
        Pulse[] pulses;

        /// <summary>Source of the random lines and speeds.</summary>
        System.Random random;

        void Start() => Initialize();

        void LateUpdate() => Advance(Time.deltaTime);

        /// <summary>Supplies the settings when the streaks are built from code.</summary>
        public void Configure(ParallaxGrid newGrid, Sprite newStreak, Color newColor, int newCount)
        {
            grid = newGrid;
            streak = newStreak;
            color = newColor;
            count = newCount;
        }

        /// <summary>Number of streaks running.</summary>
        public int Count => pulses == null ? 0 : pulses.Length;

        /// <summary>Creates the streaks, spread over the view. Safe to call more than once.</summary>
        public void Initialize()
        {
            if (pulses != null || grid == null || grid.View == null) return;
            random = new System.Random(seed);
            var own = GetComponent<SpriteRenderer>();
            pulses = new Pulse[count];
            for (int i = 0; i < count; i++)
            {
                var body = new GameObject("Pulse").AddComponent<SpriteRenderer>();
                body.transform.SetParent(transform, false);
                body.sprite = streak;
                body.color = color;
                if (own != null)
                {
                    body.sortingLayerID = own.sortingLayerID;
                    body.sortingOrder = own.sortingOrder + 1;
                }
                pulses[i].Body = body;
                pulses[i].Vertical = i % 2 == 0;
                if (pulses[i].Vertical) body.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                Restart(ref pulses[i], (float)random.NextDouble());
            }
        }

        /// <summary>Moves every streak and restarts the ones that left the view.</summary>
        /// <param name="dt">Seconds since the last call.</param>
        public void Advance(float dt)
        {
            Initialize();
            if (pulses == null) return;
            for (int i = 0; i < pulses.Length; i++)
            {
                var step = (pulses[i].Vertical ? Vector2.up : Vector2.right) * (pulses[i].Speed * dt);
                pulses[i].Position += step;
                if (!InReach(pulses[i])) Restart(ref pulses[i], 0f);
                var world = grid.PatternToWorld(pulses[i].Position);
                pulses[i].Body.transform.position = new Vector3(world.x, world.y, transform.position.z);
            }
        }

        /// <summary>True while a streak is in the view or close enough that its tail still shows.</summary>
        bool InReach(Pulse pulse)
        {
            var offset = grid.PatternToWorld(pulse.Position) - (Vector2)grid.View.transform.position;
            var reach = grid.ViewHalfSize + Vector2.one * (TailLength + grid.LineSpacing);
            return Mathf.Abs(offset.x) <= reach.x && Mathf.Abs(offset.y) <= reach.y;
        }

        /// <summary>Length of a streak in units.</summary>
        float TailLength => streak != null ? streak.bounds.size.x : 0f;

        /// <summary>Puts a streak on a random line that crosses the view.</summary>
        /// <param name="progress">How far along the view it starts: 0 at the edge it enters from, 1 at the far edge.</param>
        void Restart(ref Pulse pulse, float progress)
        {
            var half = grid.ViewHalfSize;
            var centre = (Vector2)grid.View.transform.position;
            var low = grid.WorldToPattern(centre - half);
            var high = grid.WorldToPattern(centre + half);
            pulse.Speed = Mathf.Lerp(speedRange.x, speedRange.y, (float)random.NextDouble());
            if (pulse.Vertical) pulse.Position = new Vector2(RandomLine(low.x, high.x), Mathf.Lerp(low.y, high.y + TailLength, progress));
            else pulse.Position = new Vector2(Mathf.Lerp(low.x, high.x + TailLength, progress), RandomLine(low.y, high.y));
        }

        /// <summary>Picks the coordinate of a grid line between two pattern coordinates.</summary>
        float RandomLine(float low, float high)
        {
            float spacing = Mathf.Max(grid.LineSpacing, 0.01f);
            int first = Mathf.CeilToInt(low / spacing), last = Mathf.FloorToInt(high / spacing);
            return (last < first ? first : random.Next(first, last + 1)) * spacing;
        }
    }
}
