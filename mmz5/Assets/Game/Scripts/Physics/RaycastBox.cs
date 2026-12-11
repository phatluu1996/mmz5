using UnityEngine;

namespace MMZ5
{
    /// <summary>
    /// Evenly spaced ray origins along the inside edges of a box.
    /// Adapted from Sebastian Lague's RaycastController (MIT).
    /// </summary>
    public sealed class RaycastBox
    {
        /// <summary>How far inside the box rays start, so touching surfaces are still detected.</summary>
        public const float Skin = 0.015f;

        /// <summary>Largest gap between neighbouring rays.</summary>
        const float MaxSpacing = 0.25f;

        /// <summary>Inner corners, refreshed by <see cref="Update"/>.</summary>
        public Vector2 BottomLeft, BottomRight, TopLeft, TopRight;

        /// <summary>Number of rays along a vertical edge.</summary>
        public int RowCount { get; private set; }

        /// <summary>Number of rays along a horizontal edge.</summary>
        public int ColumnCount { get; private set; }

        /// <summary>Distance between rays along a vertical edge.</summary>
        public float RowSpacing { get; private set; }

        /// <summary>Distance between rays along a horizontal edge.</summary>
        public float ColumnSpacing { get; private set; }

        /// <summary>Recalculates the origins from a box collider.</summary>
        /// <remarks>Reads the transform directly, so it is right before physics has synchronised.</remarks>
        public void Update(BoxCollider2D collider)
        {
            Vector2 scale = collider.transform.lossyScale;
            Vector2 center = (Vector2)collider.transform.position + collider.offset * scale;
            Vector2 half = collider.size * scale * 0.5f - Vector2.one * Skin;

            BottomLeft = center - half;
            TopRight = center + half;
            BottomRight = new Vector2(TopRight.x, BottomLeft.y);
            TopLeft = new Vector2(BottomLeft.x, TopRight.y);

            RowCount = Mathf.Max(2, Mathf.CeilToInt(half.y * 2f / MaxSpacing) + 1);
            ColumnCount = Mathf.Max(2, Mathf.CeilToInt(half.x * 2f / MaxSpacing) + 1);
            RowSpacing = half.y * 2f / (RowCount - 1);
            ColumnSpacing = half.x * 2f / (ColumnCount - 1);
        }
    }
}
