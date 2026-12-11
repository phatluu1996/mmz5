using NUnit.Framework;
using UnityEngine;

namespace MMZ5.Tests
{
    /// <summary>Checks how the grid background lines up with the view.</summary>
    public sealed class ParallaxGridTests
    {
        Camera view;
        ParallaxGrid grid;

        [SetUp]
        public void SetUp()
        {
            view = new GameObject("view").AddComponent<Camera>();
            view.orthographic = true;
            view.orthographicSize = 8f;
            view.aspect = 16f / 9f;
            grid = new GameObject("grid", typeof(SpriteRenderer)).AddComponent<ParallaxGrid>();
            grid.Configure(view, 6f, 1.5f, 0.6f, Vector2.zero);
            grid.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(view.gameObject);
            Object.DestroyImmediate(grid.gameObject);
        }

        [Test]
        public void ScrollAddsTheViewsShareAndTheDrift()
        {
            var scroll = ParallaxGrid.Scroll(new Vector2(10f, 4f), 0.5f, new Vector2(1f, -2f), 3f);
            Assert.AreEqual(8f, scroll.x, 0.0001f);
            Assert.AreEqual(-4f, scroll.y, 0.0001f);
        }

        [Test]
        public void PatternAndWorldConvertBothWays()
        {
            view.transform.position = new Vector3(13f, 5f, -10f);
            var point = new Vector2(2.5f, -7f);
            var back = grid.WorldToPattern(grid.PatternToWorld(point));
            Assert.AreEqual(point.x, back.x, 0.0001f);
            Assert.AreEqual(point.y, back.y, 0.0001f);
        }

        [Test]
        public void GridSlidesAcrossTheScreenByItsDepth()
        {
            var point = new Vector2(3f, 3f);
            float before = grid.PatternToWorld(point).x - view.transform.position.x;
            view.transform.position += Vector3.right * 10f;
            float after = grid.PatternToWorld(point).x - view.transform.position.x;
            Assert.AreEqual(-6f, after - before, 0.0001f);
        }

        [Test]
        public void TilesAlwaysCoverTheView()
        {
            var tiles = grid.GetComponent<SpriteRenderer>();
            foreach (float x in new[] { 0f, 3.7f, -41.2f, 250.9f })
            {
                view.transform.position = new Vector3(x, x * 0.3f, -10f);
                grid.Place();
                Vector2 corner = grid.transform.position;
                Vector2 low = (Vector2)view.transform.position - grid.ViewHalfSize;
                Vector2 high = (Vector2)view.transform.position + grid.ViewHalfSize;
                // Positions are snapped to a pixel, hence the small allowance.
                Assert.LessOrEqual(corner.x, low.x + 0.07f);
                Assert.LessOrEqual(corner.y, low.y + 0.07f);
                Assert.GreaterOrEqual(corner.x + tiles.size.x, high.x);
                Assert.GreaterOrEqual(corner.y + tiles.size.y, high.y);
            }
        }

        [Test]
        public void TilesStayAlignedToThePattern()
        {
            view.transform.position = new Vector3(17.3f, 2.1f, -10f);
            grid.Place();
            var corner = grid.WorldToPattern(grid.transform.position);
            Assert.AreEqual(0f, Mathf.DeltaAngle(0f, corner.x / 6f * 360f), 5f);
            Assert.AreEqual(0f, Mathf.DeltaAngle(0f, corner.y / 6f * 360f), 5f);
        }

        [Test]
        public void PulsesStayOnGridLines()
        {
            var pulses = grid.gameObject.AddComponent<GridPulses>();
            pulses.Configure(grid, null, Color.white, 6);
            pulses.Initialize();
            Assert.AreEqual(6, pulses.Count);
            for (int i = 0; i < 600; i++) pulses.Advance(1f / 60f);
            int index = 0;
            foreach (Transform child in grid.transform)
            {
                var at = grid.WorldToPattern(child.position);
                float across = index++ % 2 == 0 ? at.x : at.y;
                Assert.AreEqual(0f, Mathf.DeltaAngle(0f, across / 1.5f * 360f), 1f);
            }
        }
    }
}
