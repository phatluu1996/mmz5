using UnityEngine;

namespace MMZ5
{
    /// <summary>A tiled grid behind the level that follows the view more slowly than the level does, and may drift by itself.</summary>
    /// <remarks>
    /// The grid lives in its own "pattern space". The renderer is one tiled sprite, just larger than the view,
    /// that is put back under the view every frame; only its alignment to the pattern changes.
    /// </remarks>
    [DefaultExecutionOrder(ExecutionOrder)]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class ParallaxGrid : MonoBehaviour
    {
        /// <summary>Runs after the camera has moved in the same frame, so the grid never lags behind it.</summary>
        public const int ExecutionOrder = 100;

        /// <summary>Size of one screen pixel in units. Positions are snapped to it so thin lines do not shimmer.</summary>
        const float PixelSize = 1f / 16f;

        [Tooltip("The view the grid stays under.")]
        [SerializeField] Camera view;

        [Tooltip("Width and height of the repeating sprite, in units.")]
        [SerializeField] float tileSize = 3f;

        [Tooltip("Distance between two neighbouring lines, in units.")]
        [SerializeField] float lineSpacing = 3f;

        [Tooltip("How much of the level's movement the grid shows: 0 is fixed to the screen, 1 moves with the level.")]
        [Range(0f, 1f)]
        [SerializeField] float depth = 0.5f;

        [Tooltip("How fast the grid slides by itself, in units per second.")]
        [SerializeField] Vector2 drift;

        /// <summary>Draws the tiles.</summary>
        SpriteRenderer tiles;

        /// <summary>Distance between two neighbouring lines, in units.</summary>
        public float LineSpacing => lineSpacing;

        /// <summary>The view the grid stays under.</summary>
        public Camera View => view;

        /// <summary>How far the pattern has slid across the screen, in units.</summary>
        Vector2 Scrolled => Scroll(ViewCentre, depth, drift, Time.time);

        /// <summary>Centre of the view in the world.</summary>
        Vector2 ViewCentre => view.transform.position;

        void Awake() => Initialize();

        void LateUpdate() => Place();

        /// <summary>Supplies the settings when the grid is built from code.</summary>
        public void Configure(Camera newView, float newTileSize, float newLineSpacing, float newDepth, Vector2 newDrift)
        {
            view = newView;
            tileSize = newTileSize;
            lineSpacing = newLineSpacing;
            depth = newDepth;
            drift = newDrift;
        }

        /// <summary>Prepares the renderer. Safe to call more than once.</summary>
        public void Initialize()
        {
            if (tiles != null) return;
            tiles = GetComponent<SpriteRenderer>();
            tiles.drawMode = SpriteDrawMode.Tiled;
        }

        /// <summary>Tells how far a grid has slid across the screen.</summary>
        /// <param name="viewCentre">Centre of the view in the world.</param>
        /// <param name="depth">Share of the level's movement the grid shows.</param>
        /// <param name="drift">The grid's own speed, in units per second.</param>
        /// <param name="time">Seconds the drift has been running.</param>
        public static Vector2 Scroll(Vector2 viewCentre, float depth, Vector2 drift, float time) =>
            viewCentre * depth + drift * time;

        /// <summary>Converts a point of the pattern to where it shows in the world right now.</summary>
        public Vector2 PatternToWorld(Vector2 point) => point - Scrolled + ViewCentre;

        /// <summary>Converts a point of the world to the point of the pattern shown there right now.</summary>
        public Vector2 WorldToPattern(Vector2 point) => point + Scrolled - ViewCentre;

        /// <summary>Half the width and height of the view, in units.</summary>
        public Vector2 ViewHalfSize => new Vector2(view.orthographicSize * view.aspect, view.orthographicSize);

        /// <summary>Puts the tiled sprite under the view, aligned to the pattern.</summary>
        public void Place()
        {
            if (view == null || tileSize <= 0f) return;
            Initialize();
            var half = ViewHalfSize;

            // The sprite's pivot is its lower left corner, and tiling starts there: start on a whole tile.
            var corner = WorldToPattern(ViewCentre - half);
            corner = new Vector2(Mathf.Floor(corner.x / tileSize), Mathf.Floor(corner.y / tileSize)) * tileSize;
            var position = PatternToWorld(corner);
            transform.position = new Vector3(Snap(position.x), Snap(position.y), transform.position.z);

            // One spare tile covers the part hidden by starting on a whole tile.
            tiles.size = new Vector2(TilesToCover(half.x * 2f), TilesToCover(half.y * 2f)) * tileSize;
        }

        /// <summary>Rounds a coordinate to the nearest screen pixel.</summary>
        static float Snap(float value) => Mathf.Round(value / PixelSize) * PixelSize;

        /// <summary>Counts the tiles needed to cover a length, plus one to spare.</summary>
        float TilesToCover(float length) => Mathf.Ceil(length / tileSize) + 1f;
    }
}
