using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace MMZ5.Tests
{
    /// <summary>Checks slopes and moving platforms, without the hero's states.</summary>
    public sealed class MotorTests
    {
        const float Dt = 1f / 60f;

        /// <summary>Far from any open scene.</summary>
        static readonly Vector3 Origin = new Vector3(-1000f, 1000f, 0f);

        readonly List<GameObject> made = new List<GameObject>();
        CharacterMotor2D motor;

        Vector2 Feet => motor.transform.position - Origin;

        [SetUp]
        public void SetUp()
        {
            Box(0f, -1f, 80f, 2f, GameLayers.Ground);
            var go = new GameObject("walker", typeof(CharacterMotor2D)) { layer = GameLayers.Player };
            made.Add(go);
            var box = go.GetComponent<BoxCollider2D>();
            box.size = new Vector2(0.9f, 2f);
            box.offset = Vector2.up;
            motor = go.GetComponent<CharacterMotor2D>();
            motor.transform.position = Origin;
            Physics2D.SyncTransforms();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var go in made) Object.DestroyImmediate(go);
            made.Clear();
        }

        [Test]
        public void ClimbsSlope()
        {
            Slope();
            Walk(10f, 60);
            Assert.Greater(Feet.y, 1f);
            Assert.IsTrue(motor.Grounded);
        }

        [Test]
        public void StaysGroundedGoingDownFast()
        {
            Slope();
            Walk(10f, 60);
            for (int i = 0; i < 40; i++)
            {
                Walk(-13f, 1);
                Assert.IsTrue(motor.Grounded, "left the ground at step " + i);
            }
            Assert.AreEqual(0f, Feet.y, 0.05f);
        }

        [TestCase(7.5f, TestName = "RunsOverACrestWithoutFalling")]
        [TestCase(13.125f, TestName = "DashesOverACrestWithoutFalling")]
        public void StaysGroundedOverACrest(float speed)
        {
            Hill();
            // Several starting points, so the crest is met at different moments of a step.
            for (float start = 8.5f; start < 8.7f; start += 0.03f)
            {
                Place(start, 2f);
                for (int i = 0; i < 60 && Feet.x > 1f; i++)
                {
                    Walk(-speed, 1);
                    Assert.IsTrue(motor.Grounded, "fell at x " + Feet.x);
                }
                Assert.AreEqual(0f, Feet.y, 0.05f);
            }
        }

        [Test]
        public void DoesNotDriftWhenStandingOnASlope()
        {
            Hill();
            // From the foot to the crest, after walking either way.
            foreach (float direction in new[] { 1f, -1f })
                for (float x = 2f; x < 8f; x += 0.1f)
                {
                    Place(x, Mathf.Clamp((x + 0.45f - 3f) * 0.5f, 0f, 2f) + 0.05f);
                    Walk(2f * direction, 3);
                    Walk(0f, 2);
                    var rest = Feet;
                    Walk(0f, 60);
                    Assert.AreEqual(rest.x, Feet.x, 0.005f, "drifted sideways from x " + rest.x);
                    Assert.AreEqual(rest.y, Feet.y, 0.005f, "drifted up or down from x " + rest.x);
                }
        }

        [Test]
        public void StillFallsOffALedge()
        {
            Box(-3f, 0.5f, 6f, 1f, GameLayers.Ground);
            Place(-1f, 1f);
            Walk(7.5f, 20);
            Assert.Greater(Feet.x, 0.45f);
            Assert.IsFalse(motor.Grounded);
        }

        [Test]
        public void SteepGroundIsAWall()
        {
            Wedge(new Vector2(3f, 0f), new Vector2(4f, 4f), new Vector2(4f, 0f));
            Walk(10f, 60);
            Assert.Less(Feet.x, 4f);
            Assert.Less(Feet.y, 0.5f);
        }

        [Test]
        public void RidesPlatformSideways()
        {
            var platform = Platform(Vector2.right * 5f);
            motor.transform.position = Origin + new Vector3(0f, 3.25f);
            RideFor(platform, 60);
            Assert.AreEqual(3f, Feet.x, 0.15f);
            Assert.AreEqual(3.25f, Feet.y, 0.05f);
        }

        [Test]
        public void RidesPlatformUpAndDown()
        {
            var platform = Platform(Vector2.up * 2f);
            motor.transform.position = Origin + new Vector3(0f, 3.25f);
            RideFor(platform, 40);
            Assert.AreEqual(5.25f, Feet.y, 0.08f);
            RideFor(platform, 40);
            Assert.AreEqual(3.25f, Feet.y, 0.15f);
        }

        /// <summary>Ramp rising from x 3 to x 7, 2 high, with flat ground on top.</summary>
        void Hill()
        {
            Wedge(new Vector2(3f, 0f), new Vector2(7f, 2f), new Vector2(7f, 0f));
            Box(9f, 1f, 4f, 2f, GameLayers.Ground);
        }

        /// <summary>Puts the walker down at a spot.</summary>
        void Place(float x, float y)
        {
            motor.transform.position = Origin + new Vector3(x, y);
            Physics2D.SyncTransforms();
            Walk(0f, 10);
        }

        /// <summary>Ramp rising from x 3 to x 11, 4 high.</summary>
        void Slope() => Wedge(new Vector2(3f, 0f), new Vector2(11f, 4f), new Vector2(11f, 0f));

        void Wedge(params Vector2[] points)
        {
            var go = new GameObject("wedge", typeof(PolygonCollider2D)) { layer = GameLayers.Ground };
            made.Add(go);
            go.transform.position = Origin;
            go.GetComponent<PolygonCollider2D>().points = points;
            Physics2D.SyncTransforms();
        }

        MovingPlatform Platform(Vector2 to)
        {
            var go = Box(0f, 3f, 4f, 0.5f, GameLayers.Ground);
            var platform = go.AddComponent<MovingPlatform>();
            platform.Configure(3f, 0f, Vector2.zero, to);
            platform.Initialize();
            Physics2D.SyncTransforms();
            return platform;
        }

        GameObject Box(float x, float y, float w, float h, int layer)
        {
            var go = new GameObject("box", typeof(BoxCollider2D)) { layer = layer };
            made.Add(go);
            go.transform.position = Origin + new Vector3(x, y);
            go.GetComponent<BoxCollider2D>().size = new Vector2(w, h);
            return go;
        }

        /// <summary>Steps the platform and the walker together, in game order.</summary>
        void RideFor(MovingPlatform platform, int steps)
        {
            Physics2D.SyncTransforms();
            for (int i = 0; i < steps; i++)
            {
                platform.Step(Dt);
                Walk(0f, 1);
            }
        }

        void Walk(float speed, int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                motor.Move(new Vector2(speed, -1f) * Dt);
                Physics2D.SyncTransforms();
            }
        }
    }
}
