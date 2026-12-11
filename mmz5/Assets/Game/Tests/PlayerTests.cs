using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MMZ5.Tests
{
    /// <summary>Drives the hero step by step with scripted input in an empty corner of the world.</summary>
    public sealed class PlayerTests
    {
        /// <summary>The unit tests count time in: one frame of the original games.</summary>
        const float Dt = 1f / 60f;
        static readonly Vector3 Origin = new Vector3(1000f, 1000f, 0f);

        sealed class Script : IIntentSource
        {
            public PlayerIntent Next;

            public PlayerIntent Consume()
            {
                var now = Next;
                Next.Pressed = Press.None;
                return now;
            }
        }

        /// <summary>Records the shots asked for instead of creating them.</summary>
        sealed class Shots : IShotLauncher
        {
            public readonly List<ChargeLevel> Levels = new List<ChargeLevel>();
            public int Direction;
            public Vector2 Origin;

            public bool TryFire(ChargeLevel level, Vector2 origin, int direction)
            {
                Levels.Add(level);
                Origin = origin;
                Direction = direction;
                return true;
            }
        }

        Shots shots;
        readonly List<Object> made = new List<Object>();
        PlayerController hero;
        Script input;

        [SetUp]
        public void SetUp()
        {
            Box(0f, -1f, 60f, 2f, GameLayers.Ground);
            var view = Make(new GameObject("view", typeof(SpriteRenderer)));
            var go = Make(new GameObject("hero", typeof(CharacterMotor2D), typeof(Health), typeof(PlayerController)) { layer = GameLayers.Player });
            go.GetComponent<Health>().Configure(Team.Player, 16);
            go.GetComponent<Health>().Restore();
            var box = go.GetComponent<BoxCollider2D>();
            box.size = new Vector2(0.9f, 2f);
            box.offset = Vector2.up;
            view.transform.SetParent(go.transform);
            go.transform.position = Origin;

            var visuals = Make(ScriptableObject.CreateInstance<PlayerVisuals>());
            visuals.idle = Clip(true); visuals.lowHealthIdle = Clip(true); visuals.run = Clip(true); visuals.crouch = Clip(false);
            visuals.dash = Clip(true); visuals.dashEnd = Clip(false); visuals.jump = Clip(false); visuals.fall = Clip(true);
            visuals.land = Clip(false); visuals.wallSlide = Clip(true); visuals.wallJump = Clip(false); visuals.wallDashJump = Clip(true); visuals.wallTurn = Clip(false);
            visuals.climb = Clip(true); visuals.ladderEnter = Clip(false); visuals.ladderExit = Clip(false);
            visuals.enterDoor = Clip(false); visuals.teleport = Clip(false); visuals.hurt = Clip(false); visuals.death = Clip(false);
            visuals.groundCombo = new[] { Attack(), Attack(), Attack() };
            var slash = visuals.saberSlash;
            slash.rise = slash.fall = Attack(); slash.run = Attack(); slash.dash = Attack(); slash.wall = Attack(); slash.ladder = Attack();
            var charged = visuals.saberCharged;
            charged.stand = Attack(); charged.rise = charged.fall = Attack(); charged.wall = Attack(); charged.ladder = Attack();
            var pose = visuals.busterShot;
            pose.stand = Clip(false); pose.run = Clip(true); pose.dash = Clip(true); pose.rise = Clip(false); pose.fall = Clip(true); pose.wall = Clip(false); pose.ladder = Clip(false);

            visuals.tripleRod = Rod(3, true);
            visuals.recoilRod = Rod(2, false);

            hero = go.GetComponent<PlayerController>();
            hero.Configure(Make(ScriptableObject.CreateInstance<PlayerTuning>()), visuals, view.AddComponent<SpriteAnimator>());
            input = new Script();
            hero.Source = input;
            hero.Initialize();
            shots = new Shots();
            hero.Weapons.Launcher = shots;
            Physics2D.SyncTransforms();
            Run(10);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var o in made) if (o != null) Object.DestroyImmediate(o);
            made.Clear();
        }

        [Test]
        public void StandsOnGround()
        {
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreEqual(0f, Feet.y, 0.03f);
        }

        [Test]
        public void RunsAtTunedSpeed()
        {
            input.Next.MoveX = 1;
            Run(60);
            Assert.AreEqual(hero.Tuning.runSpeed, Feet.x, 0.2f);
        }

        [Test]
        public void HeldJumpGoesHigherThanTap()
        {
            float held = PeakOfJump(true);
            Run(90);
            float tap = PeakOfJump(false);
            Assert.AreEqual(hero.Tuning.jumpHeight, held, 0.2f);
            Assert.Less(tap, held * 0.6f);
        }

        [Test]
        public void LandsAfterJump()
        {
            input.Next.Pressed = Press.Jump;
            Run(90);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
        }

        [Test]
        public void DashIsFasterAndEnds()
        {
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Dash;
            Run(20);
            Assert.AreSame(hero.Dash, hero.Machine.Current);
            Assert.Greater(Feet.x, hero.Tuning.runSpeed * 20f * Dt * 1.5f);
            Run(30);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
        }

        [Test]
        public void DashJumpKeepsSpeed()
        {
            input.Next.MoveX = 1;
            input.Next.DashHeld = input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Dash;
            Run(5);
            input.Next.Pressed = Press.Jump;
            Run(10);
            Assert.AreSame(hero.Air, hero.Machine.Current);
            Assert.AreEqual(hero.Tuning.dashSpeed, hero.Velocity.x, 0.01f);
        }

        [Test]
        public void SlidesDownWallAndKicksOff()
        {
            Box(3f, 10f, 1f, 22f, GameLayers.Ground);
            Physics2D.SyncTransforms();
            input.Next.MoveX = 1;
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(42);
            Assert.AreSame(hero.WallSlide, hero.Machine.Current);
            Assert.AreEqual(-hero.Tuning.wallSlideSpeed, hero.Velocity.y, 0.01f);
            input.Next.Pressed = Press.Jump;
            Run(4);
            Assert.AreSame(hero.Air, hero.Machine.Current);
            Assert.Less(hero.Velocity.x, 0f);
            Assert.Greater(hero.Velocity.y, 0f);
        }

        [Test]
        public void DoesNotPassThroughWallWhileDashing()
        {
            Box(3f, 2f, 1f, 6f, GameLayers.Ground);
            Physics2D.SyncTransforms();
            input.Next.MoveX = 1;
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Dash;
            Run(60);
            Assert.Less(Feet.x, 2.51f - 0.45f);
        }

        [Test]
        public void JumpsUpThroughOneWayAndDropsDown()
        {
            Box(0f, 2f, 6f, 0.5f, GameLayers.OneWay);
            Physics2D.SyncTransforms();
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(80);
            Assert.AreEqual(2.25f, Feet.y, 0.05f);
            input.Next.MoveY = -1;
            input.Next.Pressed = Press.Jump;
            Run(40);
            Assert.AreEqual(0f, Feet.y, 0.05f);
        }

        [Test]
        public void SwingHitsOnceEach()
        {
            var target = Box(1.5f, 1f, 1f, 2f, GameLayers.Enemy).AddComponent<Health>();
            target.Restore();
            Physics2D.SyncTransforms();
            input.Next.Pressed = Press.Attack;
            Run(60);
            Assert.AreEqual(target.Max - 2, target.Current);
        }

        [Test]
        public void ComboChainsThreeSwings()
        {
            var target = Box(1.5f, 1f, 1f, 2f, GameLayers.Enemy).AddComponent<Health>();
            target.Restore();
            Physics2D.SyncTransforms();
            // Keep pressing until the third swing is under way, then let it finish.
            for (int i = 0; i < 25; i++) { input.Next.Pressed = Press.Attack; Run(1); }
            Run(40);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreEqual(target.Max - 6, target.Current);
        }

        [Test]
        public void LandingPlaysOnceThenIdles()
        {
            int landings = 0;
            hero.Landed += () => landings++;
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            for (int i = 0; i < 90 && landings == 0; i++) Run(1);
            Assert.AreEqual(1, landings);
            Assert.AreSame(hero.Visuals.land, hero.Animator.Clip);
            Run(30);
            Assert.AreSame(hero.Visuals.idle, hero.Animator.Clip);
            Assert.AreEqual(1, landings);
        }

        [Test]
        public void LandingNeverDelaysRunning()
        {
            bool landed = false;
            hero.Landed += () => landed = true;
            input.Next.MoveX = 1;
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            for (int i = 0; i < 90 && !landed; i++) Run(1);
            float x = Feet.x;
            Run(1);
            Assert.AreSame(hero.Visuals.run, hero.Animator.Clip);
            Assert.AreEqual(hero.Tuning.runSpeed * Dt, Feet.x - x, 0.001f);
        }

        [Test]
        public void LandingCanBeCutByAJump()
        {
            bool landed = false;
            hero.Landed += () => landed = true;
            input.Next.Pressed = Press.Jump;
            for (int i = 0; i < 90 && !landed; i++) Run(1);
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(2);
            Assert.AreSame(hero.Air, hero.Machine.Current);
            Assert.Greater(hero.Velocity.y, 0f);
        }

        [Test]
        public void AirSlashIsCutByLanding()
        {
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(6);
            bool landed = false;
            hero.Landed += () => landed = true;
            input.Next.JumpHeld = false;
            input.Next.Pressed = Press.Attack;
            for (int i = 0; i < 40 && !landed; i++) Run(1);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.land, hero.Animator.Clip);
        }

        [Test]
        public void DashLeavesDustAndLandingDoesNot()
        {
            var burst = Make(new GameObject("dust", typeof(SpriteRenderer), typeof(SpriteAnimator), typeof(OneShotEffect)));
            var puff = Make(new GameObject("puff", typeof(SpriteRenderer), typeof(SpriteAnimator), typeof(OneShotEffect)));
            var effects = hero.gameObject.AddComponent<PlayerEffects>();
            effects.Configure(burst.GetComponent<OneShotEffect>(), puff.GetComponent<OneShotEffect>());
            effects.Initialize();
            input.Next.Pressed = Press.Jump;
            Run(30);
            Assert.AreEqual(2, CountEffects());
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Dash;
            Run(2);
            // The burst at the start, plus the two prefabs.
            Assert.AreEqual(3, CountEffects());
            Run(20);
            // A puff every 0.15 seconds: two more in 22 frames.
            Assert.AreEqual(5, CountEffects());
        }

        [Test]
        public void DashEndsWithABrake()
        {
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Dash;
            Run(34);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.dashEnd, hero.Animator.Clip);
            Run(30);
            Assert.AreSame(hero.Visuals.idle, hero.Animator.Clip);
        }

        [Test]
        public void WallJumpsHaveTheirOwnPoses()
        {
            SlideDownAWall();
            input.Next.Pressed = Press.Jump;
            Run(2);
            Assert.AreSame(hero.Visuals.wallJump, hero.Animator.Clip);
        }

        [Test]
        public void PlainWallJumpFacesTheWallWithNoSteeringForSevenFrames()
        {
            SlideDownAWall();
            input.Next.MoveX = -1;
            input.Next.Pressed = Press.Jump;
            Run(6);
            Assert.AreEqual(1, hero.Facing);
            Assert.AreEqual(-hero.Tuning.wallJumpPushSpeed, hero.Velocity.x, 0.01f);
            Run(4);
            Assert.AreEqual(-1, hero.Facing);
        }

        [Test]
        public void TurningAwayAfterAPlainWallJumpShowsTheTurn()
        {
            // A short turn, so it ends while the hero is still rising.
            hero.Visuals.wallTurn.frames = new Sprite[2];
            SlideDownAWall();
            input.Next.MoveX = -1;
            input.Next.Pressed = Press.Jump;
            Run(6);
            Assert.AreSame(hero.Visuals.wallJump, hero.Animator.Clip);
            Run(4);
            Assert.AreSame(hero.Visuals.wallTurn, hero.Animator.Clip);
            Run(9);
            Assert.AreSame(hero.Visuals.jump, hero.Animator.Clip);
        }

        [Test]
        public void KickFromASlideLeavesMoreRoomThanThePushAlone()
        {
            SlideDownAWall();
            float start = Feet.x;
            input.Next.MoveX = 0;
            input.Next.Pressed = Press.Jump;
            Run(10);
            float pushed = hero.Tuning.wallJumpPushSpeed * hero.Tuning.wallPushTime;
            Assert.AreEqual(pushed + hero.Tuning.wallKickGap, start - Feet.x, 0.1f);
        }

        [Test]
        public void HoldingTowardTheWallReturnsToItAfterThePush()
        {
            SlideDownAWall();
            input.Next.Pressed = Press.Jump;
            Run(6);
            Assert.Less(hero.Velocity.x, 0f);
            Run(4);
            Assert.Greater(hero.Velocity.x, 0f);
        }

        [Test]
        public void ReleasingJumpInTheFirstTwoFramesOfAWallJumpWaits()
        {
            SlideDownAWall();
            input.Next.Pressed = Press.Jump;
            Run(1);
            input.Next.JumpHeld = false;
            Run(1);
            Assert.Greater(hero.Velocity.y, 0f);
            Assert.Less(hero.Velocity.x, 0f);
            Run(2);
            Assert.LessOrEqual(hero.Velocity.y, 0f);
        }

        [Test]
        public void JumpPressInTheFirstTwoFramesOfAWallJumpDoesNotKickAgain()
        {
            SlideDownAWall();
            input.Next.Pressed = Press.Jump;
            Run(1);
            float rising = hero.Velocity.y;
            input.Next.Pressed = Press.Jump;
            hero.Step(Dt * 0.5f);
            Assert.Less(hero.Velocity.y, rising);
        }

        [Test]
        public void PlainWallJumpStartsPushingOnTheSecondFrame()
        {
            SlideDownAWall();
            input.Next.Pressed = Press.Jump;
            hero.Step(Dt * 0.5f);
            hero.Step(Dt * 0.5f);
            Assert.AreEqual(0f, hero.Velocity.x, 0.01f);
            Assert.Greater(hero.Velocity.y, 0f);
            Run(1);
            Assert.AreEqual(-hero.Tuning.wallJumpPushSpeed, hero.Velocity.x, 0.01f);
        }

        [Test]
        public void WallJumpWithDashHeldHasItsOwnPushDelay()
        {
            hero.Tuning.wallDashJumpPushDelay = 4f * Dt;
            SlideDownAWall();
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(3);
            Assert.AreEqual(0f, hero.Velocity.x, 0.01f);
            Run(3);
            Assert.AreEqual(-hero.Tuning.wallDashJumpPushSpeed, hero.Velocity.x, 0.01f);
        }

        [Test]
        public void WallJumpWithDashHeldHasItsOwnPushSpeed()
        {
            hero.Tuning.wallDashJumpPushSpeed = 16f;
            SlideDownAWall();
            input.Next.MoveX = -1;
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(5);
            Assert.AreEqual(-16f, hero.Velocity.x, 0.01f);
            Run(5);
            Assert.AreEqual(-hero.Tuning.dashSpeed, hero.Velocity.x, 0.01f);
        }

        [Test]
        public void WallJumpWithDashHeldHasItsOwnInputLock()
        {
            hero.Tuning.wallDashJumpInputLock = 6f * Dt;
            SlideDownAWall();
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(1);
            input.Next.JumpHeld = false;
            Run(3);
            Assert.Greater(hero.Velocity.y, 0f);
            Run(4);
            Assert.LessOrEqual(hero.Velocity.y, 0f);
        }

        [Test]
        public void ReleasingJumpEndsAWallJumpAfterTheFirstTwoFrames()
        {
            SlideDownAWall();
            input.Next.Pressed = Press.Jump;
            Run(3);
            Assert.Less(hero.Velocity.x, 0f);
            input.Next.JumpHeld = false;
            Run(1);
            Assert.LessOrEqual(hero.Velocity.y, 0f);
            Assert.Greater(hero.Velocity.x, 0f);
        }

        [Test]
        public void JumpPressNearAWallKicksOffItWithoutSliding()
        {
            StandBesideAWall(0.1f);
            input.Next = new PlayerIntent { JumpHeld = true, Pressed = Press.Jump };
            Run(10);
            Assert.AreEqual(0f, hero.Velocity.x, 0.01f);
            input.Next.Pressed = Press.Jump;
            Run(3);
            Assert.AreEqual(-hero.Tuning.wallJumpPushSpeed, hero.Velocity.x, 0.01f);
            Assert.AreEqual(1, hero.Facing);
        }

        [Test]
        public void JumpPressFarFromAWallDoesNotKick()
        {
            StandBesideAWall(0.3f);
            input.Next = new PlayerIntent { JumpHeld = true, Pressed = Press.Jump };
            Run(10);
            input.Next.Pressed = Press.Jump;
            Run(2);
            Assert.AreEqual(0f, hero.Velocity.x, 0.01f);
        }

        [Test]
        public void WallJumpWithDashHeldIsFastAndHasItsOwnPose()
        {
            SlideDownAWall();
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(2);
            Assert.AreSame(hero.Visuals.wallDashJump, hero.Animator.Clip);
            Assert.AreEqual(-hero.Tuning.wallDashJumpPushSpeed, hero.Velocity.x, 0.01f);
        }

        [Test]
        public void CrouchLowersTheBodyAndStandsUpAgain()
        {
            input.Next.MoveY = -1;
            Run(3);
            Assert.AreSame(hero.Crouch, hero.Machine.Current);
            Assert.AreEqual(hero.Tuning.crouchHeight, hero.Motor.Height, 0.001f);
            input.Next.MoveX = 1;
            Run(10);
            Assert.AreEqual(0f, Feet.x, 0.001f);
            input.Next = default;
            Run(2);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreEqual(2f, hero.Motor.Height, 0.001f);
        }

        [Test]
        public void CannotStandUpUnderALowCeiling()
        {
            input.Next.MoveY = -1;
            Run(3);
            Box(0f, 1.75f, 4f, 1f, GameLayers.Ground);
            Physics2D.SyncTransforms();
            input.Next.MoveY = 0;
            input.Next.Pressed = Press.Jump;
            Run(5);
            Assert.AreSame(hero.Crouch, hero.Machine.Current);
        }

        [Test]
        public void HitKnocksBackThenGrantsSafety()
        {
            var hit = new DamageInfo(2, 1, Team.Enemy);
            Assert.IsTrue(hero.Health.TakeDamage(hit));
            Run(6);
            Assert.AreSame(hero.Hurt, hero.Machine.Current);
            Assert.AreEqual(6f * hero.Tuning.knockbackSpeed * Dt, Feet.x, 0.02f);
            Assert.IsFalse(hero.Health.TakeDamage(hit));
            Run(30);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.IsFalse(hero.Health.TakeDamage(hit));
            Run(90);
            Assert.IsTrue(hero.Health.TakeDamage(hit));
            Assert.AreEqual(12, hero.Health.Current);
        }

        [Test]
        public void LowHealthChangesTheStandingPose()
        {
            hero.Health.TakeDamage(new DamageInfo(12, 1, Team.Enemy));
            Run(60);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.lowHealthIdle, hero.Animator.Clip);
        }

        [Test]
        public void DefeatBringsTheHeroBackToTheStart()
        {
            input.Next.MoveX = 1;
            Run(30);
            input.Next = default;
            hero.Health.TakeDamage(new DamageInfo(99, 1, Team.Enemy));
            Run(2);
            Assert.AreSame(hero.Down, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.death, hero.Animator.Clip);
            Run(125);
            Assert.AreSame(hero.Teleport, hero.Machine.Current);
            Run(40);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreEqual(0f, Feet.x, 0.01f);
            Assert.AreEqual(hero.Health.Max, hero.Health.Current);
        }

        [Test]
        public void ParalysisEndsByItselfAndStillAllowsHits()
        {
            hero.Paralyze(0.5f);
            Run(10);
            Assert.AreSame(hero.Down, hero.Machine.Current);
            Assert.IsFalse(hero.Health.Invulnerable);
            Run(30);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
        }

        [Test]
        public void TeleportsOutAndBack()
        {
            input.Next.MoveX = 1;
            Run(30);
            input.Next = default;
            bool gone = false;
            hero.TeleportOut(() => gone = true);
            Run(5);
            Assert.IsTrue(hero.Health.Invulnerable);
            Run(25);
            Assert.IsTrue(gone);
            Assert.AreSame(hero.Teleport, hero.Machine.Current);
            hero.ReturnToSpawn();
            Run(30);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreEqual(0f, Feet.x, 0.01f);
        }

        [Test]
        public void DoorLeadsToItsPartner()
        {
            var near = Zone(0f, 1.25f, 1.5f, 2.5f).AddComponent<Door>();
            var far = Zone(10f, 1.25f, 1.5f, 2.5f).AddComponent<Door>();
            near.Configure(far);
            far.Configure(near);
            input.Next.Pressed = Press.Up;
            Run(2);
            Assert.AreSame(hero.EnterDoor, hero.Machine.Current);
            // Control is locked for the whole trip.
            input.Next.MoveX = -1;
            Run(40);
            Assert.AreSame(hero.EnterDoor, hero.Machine.Current);
            input.Next = default;
            Run(30);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreEqual(10f, Feet.x, 0.01f);
        }

        [Test]
        public void ClimbsALadderUpAndDown()
        {
            LadderWithLedge();
            input.Next.MoveY = 1;
            Run(2);
            Assert.AreSame(hero.Climb, hero.Machine.Current);
            Run(80);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreEqual(6f, Feet.y, 0.03f);

            input.Next.MoveY = -1;
            Run(2);
            Assert.AreSame(hero.Climb, hero.Machine.Current);
            Run(90);
            Assert.AreEqual(0f, Feet.y, 0.03f);
            Assert.AreNotSame(hero.Climb, hero.Machine.Current);
        }

        [Test]
        public void StepsOffALadderOnceAThirdOfTheBodyIsAboveItsTop()
        {
            LadderWithLedge();
            // A third of the two-unit body is above the top when the feet are this high.
            float top = 6f - 2f * 2f / 3f;
            input.Next.MoveY = 1;
            Run(40);
            Assert.AreSame(hero.Climb, hero.Machine.Current);
            Assert.Less(Feet.y, top);
            // Climbing all the way to the top would take until frame 64.
            Run(15);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreEqual(6f, Feet.y, 0.03f);
            Assert.AreSame(hero.Visuals.ladderExit, hero.Animator.Clip);

            // Stepping back on starts where climbing up ended.
            Run(30);
            input.Next.MoveY = -1;
            Run(1);
            Assert.AreSame(hero.Climb, hero.Machine.Current);
            Assert.AreEqual(top, Feet.y, 0.03f);
        }

        [Test]
        public void HangsStillOnALadderAndJumpLetsGo()
        {
            LadderWithLedge();
            input.Next.MoveY = 1;
            Run(20);
            input.Next = default;
            float y = Feet.y;
            Run(30);
            Assert.AreEqual(y, Feet.y, 0.001f);
            Assert.Greater(y, 1f);
            input.Next.Pressed = Press.Jump;
            Run(3);
            Assert.AreSame(hero.Air, hero.Machine.Current);
            Assert.Less(Feet.y, y);
        }

        [Test]
        public void SpikesHurtOnceThenWaitForSafetyToEnd()
        {
            var spikes = Zone(0f, 0.2f, 2f, 0.4f).AddComponent<DamageZone>();
            spikes.Configure(4);
            spikes.Step();
            Assert.AreEqual(12, hero.Health.Current);
            Run(1);
            spikes.Step();
            Assert.AreEqual(12, hero.Health.Current);
        }

        [Test]
        public void SubButtonFiresTheBusterShotWithItsPose()
        {
            input.Next.Pressed = Press.SubAttack;
            Run(1);
            Assert.AreEqual(new[] { ChargeLevel.None }, shots.Levels.ToArray());
            Assert.AreEqual(1, shots.Direction);
            Assert.AreSame(hero.Visuals.busterShot.stand, hero.Animator.Clip);
            Run(30);
            Assert.AreSame(hero.Visuals.idle, hero.Animator.Clip);
        }

        [Test]
        public void SwappingExchangesTheWeaponsOfTheTwoButtons()
        {
            input.Next.Pressed = Press.Swap;
            Run(1);
            Assert.AreEqual(WeaponKind.BusterShot, hero.Weapons.Loadout.Main);
            input.Next.Pressed = Press.Attack;
            Run(1);
            Assert.AreEqual(1, shots.Levels.Count);
            input.Next.Pressed = Press.SubAttack;
            Run(2);
            Assert.AreSame(hero.Combo, hero.Machine.Current);
        }

        [Test]
        public void ShootingWhileRunningKeepsTheStride()
        {
            input.Next.MoveX = 1;
            Run(10);
            int stride = hero.Animator.Frame;
            input.Next.Pressed = Press.SubAttack;
            Run(1);
            Assert.AreSame(hero.Visuals.busterShot.run, hero.Animator.Clip);
            Assert.AreEqual(hero.Tuning.runSpeed, hero.Velocity.x, 0.01f);
            Assert.That(hero.Animator.Frame, Is.InRange(stride, stride + 1));
            Run(30);
            Assert.AreSame(hero.Visuals.run, hero.Animator.Clip);
        }

        [Test]
        public void ShootingWhileDashingShowsTheDashPoseAndKeepsItsStride()
        {
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Dash;
            Run(8);
            Assert.AreSame(hero.Dash, hero.Machine.Current);
            int stride = hero.Animator.Frame;
            input.Next.Pressed = Press.SubAttack;
            Run(1);
            Assert.AreSame(hero.Visuals.busterShot.dash, hero.Animator.Clip);
            Assert.That(hero.Animator.Frame, Is.InRange(stride, stride + 1));
            Assert.AreSame(hero.Dash, hero.Machine.Current);
            // A second shot does not start the looping pose again.
            Run(8);
            stride = hero.Animator.Frame;
            input.Next.Pressed = Press.SubAttack;
            Run(1);
            Assert.AreEqual(2, shots.Levels.Count);
            Assert.That(hero.Animator.Frame, Is.InRange(stride, stride + 1));
        }

        [Test]
        public void RunningSlashBladeFollowsTheHand()
        {
            var body = Picture();
            var swing = hero.Visuals.saberSlash.run.clip;
            swing.loop = true;
            for (int i = 0; i < swing.frames.Length; i++) swing.frames[i] = body;
            hero.Visuals.runSlashBlade = Clip(false);
            hero.Visuals.runSlashGrips = new[] { new HandGrip { body = body, offset = new Vector2(-1f, 2f) } };
            var blade = Make(new GameObject("blade", typeof(SpriteRenderer), typeof(SpriteAnimator)));
            blade.transform.SetParent(hero.Animator.transform, false);
            var effects = hero.gameObject.AddComponent<PlayerEffects>();
            effects.ConfigureWeapons(blade.GetComponent<SpriteAnimator>(), null, null, null);
            effects.Initialize();
            input.Next.MoveX = -1;
            Run(10);
            input.Next.Pressed = Press.Attack;
            Run(2);
            Assert.IsTrue(blade.GetComponent<SpriteRenderer>().enabled);
            // Behind the hero, who runs to the left.
            Assert.AreEqual(1f, blade.transform.localPosition.x, 0.001f);
            Assert.AreEqual(2f, blade.transform.localPosition.y, 0.001f);
        }

        [Test]
        public void WeaponKeysStepThroughTheWeaponsPassingOverTheOtherButtons()
        {
            var loadout = new WeaponLoadout();
            loadout.NextMain();
            Assert.AreEqual(WeaponKind.TripleRod, loadout.Main);
            loadout.NextSub();
            Assert.AreEqual(WeaponKind.RecoilRod, loadout.Sub);
            loadout.NextSub();
            Assert.AreEqual(WeaponKind.ZSaber, loadout.Sub);
            loadout.NextMain();
            Assert.AreEqual(WeaponKind.RecoilRod, loadout.Main);
            loadout.NextMain();
            Assert.AreEqual(WeaponKind.BusterShot, loadout.Main);

            input.Next.Pressed = Press.NextMain;
            Run(1);
            Assert.AreEqual(WeaponKind.TripleRod, hero.Weapons.Loadout.Main);
        }

        [Test]
        public void TripleRodThrustsWhereItIsPointedAndReachesFurtherWithEachPress()
        {
            Equip(WeaponKind.TripleRod);
            input.Next.MoveX = 1;
            input.Next.MoveY = 1;
            input.Next.Pressed = Press.Attack;
            Run(2);
            Assert.AreSame(hero.RodThrust, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.tripleRod.ground[0].upForward, hero.Animator.Clip);
            Assert.AreEqual(0f, hero.Velocity.x, 0.01f);
            // The next press goes on along the same line, even when the stick has moved.
            input.Next.MoveY = 0;
            input.Next.Pressed = Press.Attack;
            Run(12);
            Assert.AreSame(hero.Visuals.tripleRod.ground[1].upForward, hero.Animator.Clip);
            input.Next.Pressed = Press.Attack;
            Run(12);
            Assert.AreSame(hero.Visuals.tripleRod.ground[2].upForward, hero.Animator.Clip);
            input.Next.MoveX = 0;
            Run(30);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
        }

        [Test]
        public void RodPointedStraightUpOnTheGroundFallsBackToTheNearestAim()
        {
            Equip(WeaponKind.RecoilRod);
            input.Next.MoveY = 1;
            input.Next.Pressed = Press.Attack;
            Run(2);
            // The Recoil Rod has no straight-up thrust on the ground.
            Assert.AreSame(hero.Visuals.recoilRod.ground[0].upForward, hero.Animator.Clip);
        }

        [Test]
        public void RodThrustInTheAirLeavesTheHeroFreeAndEndsOnLanding()
        {
            Equip(WeaponKind.TripleRod);
            input.Next.MoveX = 1;
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(5);
            input.Next.MoveY = -1;
            input.Next.MoveX = 0;
            input.Next.Pressed = Press.Attack;
            Run(2);
            Assert.AreSame(hero.Air, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.tripleRod.air.down, hero.Animator.Clip);
            input.Next.MoveY = 0;
            Run(60);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.IsFalse(hero.Weapons.Covering);
        }

        [Test]
        public void ChargedRecoilRodThrowsTheHeroBackFromAWall()
        {
            Box(2f, 2f, 1f, 6f, GameLayers.Ground);
            // The original has no such push; the tuning value turns it on.
            hero.Tuning.recoilPushSpeed = 15f;
            Equip(WeaponKind.RecoilRod);
            ChargeMain();
            Assert.AreSame(hero.RodThrust, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.recoilRod.chargedGround.forward, hero.Animator.Clip);
            float start = Feet.x;
            Run(12);
            Assert.Less(Feet.x, start - 0.5f);
            Run(40);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreEqual(0f, hero.Velocity.x, 0.01f);
        }

        [Test]
        public void ChargedRecoilRodInOpenAirThrowsNothing()
        {
            Equip(WeaponKind.RecoilRod);
            ChargeMain();
            float start = Feet.x;
            Run(30);
            Assert.AreEqual(start, Feet.x, 0.01f);
        }

        [Test]
        public void ChargedRecoilRodPointedDownLaunchesHigherThanAJump()
        {
            Equip(WeaponKind.RecoilRod);
            input.Next.MoveY = -1;
            ChargeMain();
            input.Next.MoveY = 0;
            float highest = 0f;
            for (int i = 0; i < 90; i++)
            {
                Run(1);
                highest = Mathf.Max(highest, Feet.y);
            }
            Assert.Greater(highest, hero.Tuning.jumpHeight * 1.5f);
        }

        [Test]
        public void TripleRodPointedDownBouncesOffAnEnemy()
        {
            Equip(WeaponKind.TripleRod);
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(25);
            Box(0f, 0.5f, 1f, 1f, GameLayers.Enemy);
            Physics2D.SyncTransforms();
            input.Next.JumpHeld = false;
            while (hero.Velocity.y > -1f) Run(1);
            input.Next.MoveY = -1;
            input.Next.Pressed = Press.Attack;
            bool bounced = false;
            for (int i = 0; i < 20 && !bounced; i++)
            {
                Run(1);
                bounced = hero.Velocity.y > 0f;
            }
            Assert.IsTrue(bounced);
            Assert.AreEqual(hero.Tuning.tripleRodBounceSpeed, hero.Velocity.y, 1f);
        }

        [Test]
        public void ChargedTripleRodSpinsOnTheSpot()
        {
            Equip(WeaponKind.TripleRod);
            ChargeMain();
            Assert.AreSame(hero.RodThrust, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.tripleRod.chargedGround.forward, hero.Animator.Clip);
        }

        [Test]
        public void ShotPoseFollowsThePosture()
        {
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump | Press.SubAttack;
            Run(3);
            Assert.AreSame(hero.Visuals.busterShot.rise, hero.Animator.Clip);
        }

        [Test]
        public void BusterChargesWhileItsButtonIsHeld()
        {
            HoldSub(20);
            Assert.IsEmpty(shots.Levels);
            HoldSub(45);
            // Nothing gathers while the pose of the shot before is still showing.
            Run(30);
            HoldSub(125);
            Assert.AreEqual(new[] { ChargeLevel.Semi, ChargeLevel.Full }, shots.Levels.ToArray());
        }

        [Test]
        public void FullyChargedSaberPlantsTheFeet()
        {
            input.Next.MoveX = 1;
            input.Next.AttackHeld = true;
            Run(125);
            Assert.AreEqual(ChargeLevel.Full, hero.Weapons.Charge);
            input.Next.AttackHeld = false;
            Run(2);
            Assert.AreSame(hero.GroundSlash, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.saberCharged.stand.clip, hero.Animator.Clip);
            Assert.AreEqual(0f, hero.Velocity.x, 0.01f);
            Run(30);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
        }

        [Test]
        public void HalfChargedSaberSwingsAsUsual()
        {
            input.Next.AttackHeld = true;
            Run(45);
            input.Next.AttackHeld = false;
            Run(2);
            Assert.AreSame(hero.Combo, hero.Machine.Current);
        }

        [Test]
        public void FullyChargedSaberInTheAirKeepsFlying()
        {
            input.Next.AttackHeld = true;
            Run(125);
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(5);
            input.Next.AttackHeld = false;
            Run(2);
            Assert.AreSame(hero.Air, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.saberCharged.rise.clip, hero.Animator.Clip);
        }

        [Test]
        public void ChargedAirSlashCarriesOnAfterLanding()
        {
            input.Next.AttackHeld = true;
            Run(125);
            input.Next.MoveX = 1;
            input.Next.Pressed = Press.Jump;
            Run(1);
            bool landed = false;
            hero.Landed += () => landed = true;
            for (int i = 0; i < 60 && !(hero.Velocity.y < 0f && Feet.y < 1.5f); i++) Run(1);
            input.Next.AttackHeld = false;
            for (int i = 0; i < 20 && !landed; i++) Run(1);
            Assert.IsTrue(landed);
            Assert.AreSame(hero.GroundSlash, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.saberCharged.stand.clip, hero.Animator.Clip);
            Assert.Greater(hero.Animator.Frame, 0);
            Run(2);
            Assert.AreEqual(0f, hero.Velocity.x, 0.01f);
            Run(25);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
        }

        [Test]
        public void RunningSlashKeepsRunning()
        {
            input.Next.MoveX = 1;
            Run(10);
            input.Next.Pressed = Press.Attack;
            Run(3);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
            Assert.AreSame(hero.Visuals.saberSlash.run.clip, hero.Animator.Clip);
            Assert.AreEqual(hero.Tuning.runSpeed, hero.Velocity.x, 0.01f);
            Run(30);
            Assert.AreSame(hero.Visuals.run, hero.Animator.Clip);
        }

        [Test]
        public void DashSlashSlidesDownToRunSpeed()
        {
            input.Next.DashHeld = true;
            input.Next.Pressed = Press.Dash;
            Run(5);
            input.Next.Pressed = Press.Attack;
            Run(1);
            Assert.AreSame(hero.GroundSlash, hero.Machine.Current);
            Assert.Greater(hero.Velocity.x, hero.Tuning.runSpeed);
            Run(17);
            Assert.AreSame(hero.GroundSlash, hero.Machine.Current);
            Assert.AreEqual(hero.Tuning.runSpeed, hero.Velocity.x, 0.01f);
            Run(10);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
        }

        [Test]
        public void WallSlideShotGoesAwayFromTheWall()
        {
            SlideDownAWall();
            input.Next.Pressed = Press.SubAttack;
            Run(1);
            Assert.AreEqual(-1, shots.Direction);
            Assert.AreSame(hero.Visuals.busterShot.wall, hero.Animator.Clip);
            Assert.AreSame(hero.WallSlide, hero.Machine.Current);
        }

        [Test]
        public void AttackingOnALadderStopsTheClimb()
        {
            LadderWithLedge();
            input.Next.MoveY = 1;
            Run(20);
            input.Next.Pressed = Press.SubAttack;
            Run(1);
            float y = Feet.y;
            Run(10);
            Assert.AreSame(hero.Visuals.busterShot.ladder, hero.Animator.Clip);
            Assert.AreEqual(y, Feet.y, 0.001f);
            Run(30);
            Assert.Greater(Feet.y, y);
            Assert.AreSame(hero.Visuals.climb, hero.Animator.Clip);
        }

        [Test]
        public void HitTakesTheAnimationBackFromAWeaponPose()
        {
            input.Next.Pressed = Press.SubAttack;
            Run(1);
            hero.Health.TakeDamage(new DamageInfo(1, 1, Team.Enemy));
            Run(1);
            Assert.AreSame(hero.Visuals.hurt, hero.Animator.Clip);
        }

        [Test]
        public void ChargeMeterReportsTheLevelLetGoOf()
        {
            var meter = new ChargeMeter();
            for (int i = 0; i < 60; i++) Assert.AreEqual(ChargeLevel.None, meter.Tick(true, 1f / 120f, 0.5f, 1f));
            Assert.AreEqual(ChargeLevel.Semi, meter.Level(0.5f, 1f));
            for (int i = 0; i < 60; i++) meter.Tick(true, 1f / 120f, 0.5f, 1f);
            Assert.AreEqual(ChargeLevel.Full, meter.Tick(false, 1f / 120f, 0.5f, 1f));
            Assert.AreEqual(ChargeLevel.None, meter.Tick(false, 1f / 120f, 0.5f, 1f));
        }

        [Test]
        public void LauncherAllowsThreeShotsAtOnce()
        {
            var launcher = hero.gameObject.AddComponent<BusterLauncher>();
            var prefab = Make(new GameObject("shot", typeof(SpriteRenderer), typeof(SpriteAnimator), typeof(Projectile))).GetComponent<Projectile>();
            prefab.Configure(Clip(true));
            launcher.Configure(prefab, prefab, prefab);
            int fired = 0;
            for (int i = 0; i < 5; i++) if (launcher.TryFire(ChargeLevel.None, Feet, 1)) fired++;
            var flying = Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None);
            foreach (var shot in flying) if (shot != prefab) Make(shot.gameObject);
            Assert.AreEqual(hero.Tuning.maxShots, fired);
            Assert.AreEqual(3, launcher.Flying);
        }

        [Test]
        public void ProjectileFliesThenDisappears()
        {
            var shot = Make(new GameObject("shot", typeof(SpriteRenderer), typeof(SpriteAnimator), typeof(Projectile))).GetComponent<Projectile>();
            shot.Configure(Clip(true));
            shot.transform.position = Origin;
            shot.Launch(new Vector2(-10f, 0f), 0.5f);
            shot.Step(0.25f);
            Assert.AreEqual(Origin.x - 2.5f, shot.transform.position.x, 0.001f);
            shot.Step(0.3f);
            Assert.IsTrue(shot == null);
        }

        [Test]
        public void SimulatesAt120StepsPerSecond() => Assert.AreEqual(120, GameClock.StepsPerSecond);

        [Test]
        public void TuningMatchesTheOriginalGame()
        {
            // Pixels per frame in the GBA games, as units per second: times 60, divided by 16.
            var t = hero.Tuning;
            Assert.AreEqual(2f * 60f / 16f, t.runSpeed, 0.001f);
            Assert.AreEqual(3.5f * 60f / 16f, t.dashSpeed, 0.001f);
            Assert.AreEqual(5f * 60f / 16f, t.JumpSpeed, 0.001f);
            Assert.AreEqual(0.25f * 3600f / 16f, t.Gravity, 0.001f);
            Assert.AreEqual(7f * 60f / 16f, t.maxFall, 0.001f);
            Assert.AreEqual(1.5f * 60f / 16f, t.wallSlideSpeed, 0.001f);
            Assert.AreEqual(4.75f * 60f / 16f, t.wallJumpSpeed, 0.001f);
        }

        [Test]
        public void LateDashMakesADashJump()
        {
            input.Next.MoveX = 1;
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(3);
            input.Next.Pressed = Press.Dash;
            Run(3);
            Assert.AreEqual(hero.Tuning.dashSpeed, hero.Velocity.x, 0.01f);
        }

        Vector2 Feet => hero.transform.position - Origin;

        float PeakOfJump(bool hold)
        {
            input.Next = new PlayerIntent { JumpHeld = hold, Pressed = Press.Jump };
            float peak = 0f;
            for (int i = 0; i < 60; i++) { Run(1); peak = Mathf.Max(peak, Feet.y); }
            input.Next = default;
            return peak;
        }

        void Run(int steps)
        {
            // The game simulates twice per original frame.
            for (int i = 0; i < steps * 2; i++) hero.Step(Dt * 0.5f);
        }

        GameObject Box(float x, float y, float w, float h, int layer)
        {
            var go = Make(new GameObject("box", typeof(BoxCollider2D)) { layer = layer });
            go.transform.position = Origin + new Vector3(x, y, 0f);
            go.GetComponent<BoxCollider2D>().size = new Vector2(w, h);
            return go;
        }

        /// <summary>Adds an area that blocks nothing, such as a door or a ladder.</summary>
        GameObject Zone(float x, float y, float w, float h)
        {
            var go = Box(x, y, w, h, 0);
            go.GetComponent<BoxCollider2D>().isTrigger = true;
            Physics2D.SyncTransforms();
            return go;
        }

        [Test]
        public void GunSitsInTheHandWhileTheShootingPoseShows()
        {
            var hand = Picture();
            var pose = hero.Visuals.busterShot.stand;
            for (int i = 0; i < pose.frames.Length; i++) pose.frames[i] = hand;
            hero.Visuals.busterGun = Clip(false);
            hero.Visuals.busterGrips = new[] { new HandGrip { body = hand, offset = new Vector2(1f, 1.5f) } };
            var gun = Make(new GameObject("gun", typeof(SpriteRenderer), typeof(SpriteAnimator)));
            gun.transform.SetParent(hero.Animator.transform, false);
            var effects = hero.gameObject.AddComponent<PlayerEffects>();
            effects.ConfigureGun(gun.GetComponent<SpriteAnimator>());
            effects.Initialize();
            hero.Face(-1);
            Run(1);
            Assert.IsFalse(gun.GetComponent<SpriteRenderer>().enabled);
            input.Next.Pressed = Press.SubAttack;
            Run(1);
            Assert.IsTrue(gun.GetComponent<SpriteRenderer>().enabled);
            // Mirrored with the hero, who faces left.
            Assert.AreEqual(-1f, gun.transform.localPosition.x, 0.001f);
            Assert.AreEqual(1.5f, gun.transform.localPosition.y, 0.001f);
            Assert.IsTrue(gun.GetComponent<SpriteRenderer>().flipX);
            Run(60);
            Assert.IsFalse(gun.GetComponent<SpriteRenderer>().enabled);
        }

        [Test]
        public void ChargeGlowIsCentredOnTheBodyAndLowerWhileCrouching()
        {
            var glowClip = Clip(true);
            glowClip.frames[0] = Picture();
            var glow = Make(new GameObject("glow", typeof(SpriteRenderer), typeof(SpriteAnimator)));
            glow.transform.SetParent(hero.Animator.transform, false);
            var effects = hero.gameObject.AddComponent<PlayerEffects>();
            effects.ConfigureWeapons(null, glow.GetComponent<SpriteAnimator>(), glowClip, glowClip);
            effects.ConfigureGlow(1.5f, 1f);
            effects.Initialize();
            input.Next.AttackHeld = true;
            Run(60);
            Vector2 middle = glowClip.frames[0].bounds.center;
            Assert.IsTrue(glow.GetComponent<SpriteRenderer>().enabled);
            Assert.AreEqual(0f, glow.transform.localPosition.x + middle.x, 0.001f);
            Assert.AreEqual(1.5f, glow.transform.localPosition.y + middle.y, 0.001f);
            input.Next.MoveY = -1;
            Run(5);
            Assert.AreSame(hero.Crouch, hero.Machine.Current);
            Assert.AreEqual(1f, glow.transform.localPosition.y + middle.y, 0.001f);
        }

        /// <summary>Makes a small sprite with its pivot in a corner, as the effect sheets have.</summary>
        Sprite Picture()
        {
            var texture = Make(new Texture2D(16, 16));
            return Make(Sprite.Create(texture, new Rect(0f, 0f, 16f, 16f), Vector2.zero, 16f));
        }

        /// <summary>Puts a weapon on the main button.</summary>
        void Equip(WeaponKind weapon)
        {
            while (hero.Weapons.Loadout.Main != weapon) hero.Weapons.Loadout.NextMain();
        }

        /// <summary>Holds the main button to a full charge and lets go.</summary>
        void ChargeMain()
        {
            input.Next.AttackHeld = true;
            Run(125);
            input.Next.AttackHeld = false;
            Run(2);
        }

        /// <summary>Makes the animations of a rod, with the aims the real one has.</summary>
        RodVisuals Rod(int steps, bool straightUp)
        {
            var rod = new RodVisuals { ground = new AimSet<SpriteClip>[steps], chainKeepsAim = straightUp };
            for (int i = 0; i < steps; i++)
                rod.ground[i] = new AimSet<SpriteClip> { forward = Clip(false), upForward = Clip(false), downForward = Clip(false), up = straightUp ? Clip(false) : null };
            rod.air = new AimSet<SpriteClip> { forward = Clip(false), upForward = Clip(false), downForward = Clip(false), down = straightUp ? Clip(false) : null };
            rod.wall = Clip(false); rod.ladder = Clip(false);
            rod.chargedGround = new AimSet<SpriteClip> { forward = Clip(false), up = straightUp ? null : Clip(false), down = straightUp ? null : Clip(false) };
            rod.chargedAir = new AimSet<SpriteClip> { forward = Clip(false), up = straightUp ? null : Clip(false), down = straightUp ? null : Clip(false) };
            rod.chargedWall = Clip(false); rod.chargedLadder = Clip(false);
            return rod;
        }

        /// <summary>Holds the sub attack button for some frames without a press, then lets go.</summary>
        void HoldSub(int frames)
        {
            input.Next.SubAttackHeld = true;
            Run(frames);
            input.Next.SubAttackHeld = false;
            Run(1);
        }

        /// <summary>Adds a ladder from the floor up to a ledge 6 units high.</summary>
        void LadderWithLedge()
        {
            Zone(0f, 3f, 1f, 6f).AddComponent<Ladder>();
            Box(0f, 5.75f, 3f, 0.5f, GameLayers.OneWay);
            Physics2D.SyncTransforms();
        }

        /// <summary>Runs until a wall on the right is being slid down.</summary>
        void SlideDownAWall()
        {
            Box(3f, 10f, 1f, 22f, GameLayers.Ground);
            Physics2D.SyncTransforms();
            input.Next.MoveX = 1;
            input.Next.JumpHeld = true;
            input.Next.Pressed = Press.Jump;
            Run(42);
            Assert.AreSame(hero.WallSlide, hero.Machine.Current);
        }

        /// <summary>Puts the hero on the floor with a tall wall on the right, a gap away from the body.</summary>
        void StandBesideAWall(float gap)
        {
            Box(3f, 10f, 1f, 22f, GameLayers.Ground);
            hero.transform.position = Origin + new Vector3(2.5f - 0.45f - gap, 0f, 0f);
            Physics2D.SyncTransforms();
            Run(2);
            Assert.AreSame(hero.Ground, hero.Machine.Current);
        }

        /// <summary>Counts the effects alive, and has them cleaned up after the test.</summary>
        int CountEffects()
        {
            var all = Object.FindObjectsByType<OneShotEffect>(FindObjectsSortMode.None);
            foreach (var effect in all) if (!made.Contains(effect.gameObject)) Make(effect.gameObject);
            return all.Length;
        }

        SpriteClip Clip(bool loop)
        {
            var c = Make(ScriptableObject.CreateInstance<SpriteClip>());
            c.frames = new Sprite[8];
            c.fps = 24f;
            c.loop = loop;
            return c;
        }

        AttackMove Attack()
        {
            var m = Make(ScriptableObject.CreateInstance<AttackMove>());
            m.clip = Clip(false);
            return m;
        }

        T Make<T>(T o) where T : Object
        {
            made.Add(o);
            return o;
        }
    }
}
