using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MMZ5.EditorTools
{
    /// <summary>Builds the hero's data from the sprite sheets, and a room to try it in.</summary>
    public static class ContentBuilder
    {
        const string Art = "Assets/Art/Sprites/Zero/";
        const string Basic = Art + "Base/SPR_Zero_Base.png";
        const string Saber = Art + "ZSaber/SPR_Zero_ZSaber_01.png";
        const string SaberRun = Art + "ZSaber/SPR_Zero_ZSaber_02.png";
        const string SaberCharge = Art + "ZSaber/SPR_Zero_ZSaber_Charge.png";
        const string SaberBlade = Art + "ZSaber/FX_ZSaber_Slash.png";
        const string Buster = Art + "BusterShot/SPR_Zero_BusterShot.png";
        const string Bullets = Art + "BusterShot/FX_BusterShot_Bullets.png";
        const string TripleRod = Art + "TripleRod/SPR_Zero_TripleRod_01.png";
        const string RecoilRod = Art + "RecoilRod/SPR_Zero_RecoilRod.png";
        const string ChargeGlow = "Assets/Art/Sprites/Effects/FX_WeaponCharge.png";
        const string Dust = "Assets/Art/Sprites/Effects/FX_DashDust.png";

        /// <summary>Pixels in one unit.</summary>
        const float PixelsPerUnit = 16f;

        /// <summary>Frames per second of the original games, which their animation lengths are counted in.</summary>
        const float OriginalFps = 60f;

        /// <summary>Pixels behind the feet of the hilt the running slash's blade grows from: the same on all its sprites.</summary>
        const int RunHiltBehind = 16;

        /// <summary>Height of that hilt above the feet on each of the running slash's sprites, in pixels. Found by matching its pixels.</summary>
        static readonly int[] RunHiltHeights = { 34, 35, 32, 32, 32, 33, 34, 33, 33, 33, 35 };

        /// <summary>Height of the middle of the charge glow above the feet, in pixels.</summary>
        const float ChargeGlowHeight = 24f;

        /// <summary>The same while crouching or dashing.</summary>
        const float LowChargeGlowHeight = 16f;

        /// <summary>
        /// Where the gun sits on each sprite of the Buster Shot sheet: sprite number, then the gun's centre in
        /// pixels forward and up from the sprite's pivot. Found by matching the bare fist of each sprite.
        /// </summary>
        static readonly int[,] GunGrips =
        {
            { 0, 16, 24 }, { 1, 17, 24 }, { 2, 16, 24 }, { 6, 13, 21 }, { 7, 14, 21 }, { 8, 14, 21 }, { 9, 14, 21 },
            { 10, 14, 27 }, { 11, 14, 27 }, { 12, 17, 23 }, { 13, 16, 22 }, { 14, 15, 23 }, { 15, 15, 21 },
            { 16, 16, 20 }, { 17, 16, 19 }, { 18, 16, 20 }, { 19, 16, 21 }, { 20, 16, 21 }, { 21, 16, 21 },
            { 22, 17, 21 }, { 23, 15, 20 }, { 24, 16, 18 }, { 25, 16, 18 }, { 26, 16, 18 }, { 27, 16, 18 },
            { 28, 15, 20 }, { 29, 13, 21 }, { 30, -18, 19 }, { 31, -19, 19 }, { 32, -19, 19 }, { 33, -19, 19 },
            { 34, 13, 19 }, { 35, 14, 19 }, { 36, 14, 19 }, { 37, 12, 25 }, { 38, 13, 25 }, { 39, 13, 25 },
            { 40, 13, 25 }, { 41, 15, 23 }, { 42, 16, 23 }, { 43, 17, 19 }, { 44, 13, 14 }, { 45, 14, 14 },
            { 46, 14, 14 }, { 47, -19, 19 },
        };
        /// <summary>Sprites per second of the rod animations: three frames of the original per sprite. An estimate.</summary>
        const float RodFps = 20f;
        const string Out = "Assets/Game/Content/";
        const string ScenePath = "Assets/Game/Scenes/SCN_Sandbox.unity";

        /// <summary>Visible height in units. The GBA shows 160 pixels, which is 10 units.</summary>
        const float ViewHeight = 16f;

        /// <summary>The hero's hit points.</summary>
        const int HeroHealth = 16;

        /// <summary>Rebuilds everything. Animations and attacks follow the content file; the test room is made anew.</summary>
        [MenuItem("MMZ5/Build Player and Sandbox")]
        public static void BuildAll()
        {
            if (EditorSceneManager.GetActiveScene().isDirty)
            {
                Debug.LogWarning("MMZ5: save the open scene first.");
                return;
            }
            foreach (var d in new[] { Out + "Animations", Out + "AttackData", Out + "Prefabs", "Assets/Game/Scenes" })
                Directory.CreateDirectory(d);
            AssetDatabase.Refresh();
            ContentStore.ExportUnsaved();
            BuildSandbox(BuildPlayer());
            FinishContent();
        }

        /// <summary>Rebuilds the hero's assets and prefab and leaves the test room as it is, hand edits included.</summary>
        [MenuItem("MMZ5/Build Player Only")]
        public static void BuildPlayerOnly()
        {
            foreach (var d in new[] { Out + "Animations", Out + "AttackData", Out + "Prefabs" })
                Directory.CreateDirectory(d);
            AssetDatabase.Refresh();
            ContentStore.ExportUnsaved();
            BuildPlayer();
            FinishContent();
        }

        /// <summary>
        /// Gives the content file the last word and saves. The numbers in this class only start an animation or an
        /// attack off; once it is in the file, the file decides, so edits made by hand are kept (D-032).
        /// </summary>
        static void FinishContent()
        {
            ContentStore.ApplyAll();
            AssetDatabase.SaveAssets();
            ContentStore.ExportAll();
        }

        /// <summary>Fills the hero's data assets and saves the prefab.</summary>
        static GameObject BuildPlayer()
        {
            var v = LoadOrCreate<PlayerVisuals>(Out + "SO_Zero_Visuals.asset");
            v.idle = Clip("Idle", Basic, 0, 5, 8, true);
            v.lowHealthIdle = ClipOf("LowHealthIdle", 14, true, 6, 7, 8, 9, 8, 7);
            v.run = Clip("Run", Basic, 11, 21, 18, true, 1);
            v.crouch = Clip("Crouch", Basic, 35, 37, 16, false);
            v.dash = Clip("Dash", Basic, 38, 42, 20, true, 1);
            // The owner's own timing: each sprite is held for two frames.
            v.dashEnd = ClipOf("DashEnd", 22, false, 43, 43, 44, 44);
            v.jump = Clip("Jump", Basic, 22, 26, 18, false);
            v.fall = Clip("Fall", Basic, 27, 31, 15, true, 2);
            v.land = Clip("Land", Basic, 32, 34, 20, false);
            v.wallSlide = Clip("WallSlide", Basic, 45, 50, 15, true, 2);
            // Timed as in the original: the push-off pose lasts 4 frames, the turn 4 frames, and the long kick loops its flight.
            // The owner's own timing: the push off the wall is held for two frames.
            v.wallJump = ClipOf("WallJump", 18, false, 51, 52, 52, 53);
            v.wallTurn = Clip("WallTurn", Basic, 54, 54, 15, false);
            v.wallDashJump = Clip("WallDashJump", Basic, 55, 58, 15, true, 1);
            v.climb = ClipOf("Climb", 10, true, 64, 65, 60, 61, 62, 63);
            // The owner's own timing for getting on and off a ladder.
            v.ladderEnter = ClipOf("LadderEnter", 12, false, 11, 66, 64);
            v.ladderExit = ClipOf("LadderExit", 14, false, 67, 66, 11, 0);
            v.enterDoor = Clip("EnterDoor", Basic, 101, 107, 12, false);
            v.teleport = Clip("Teleport", Basic, 81, 100, 24, false);
            v.hurt = Clip("Hurt", Basic, 68, 70, 12, false);
            v.death = ClipOf("Death", 12, false, 71, 108, 109);
            v.groundCombo = new[]
            {
                Attack("ZSaberSlash1", 0, 7, 2, 1, 3, 4),
                Attack("ZSaberSlash2", 8, 16, 2, 0, 3, 5),
                Attack("ZSaberSlash3", 17, 27, 4, 3, 6, 10),
            };
            BuildWeaponVisuals(v);
            BuildTripleRod(v.tripleRod);
            BuildRecoilRod(v.recoilRod);
            EditorUtility.SetDirty(v);
            // Before the prefab is made, so it starts on the sprite the content file names.
            ContentStore.ApplyAll();
            var tuning = LoadOrCreate<PlayerTuning>(Out + "SO_Zero_Tuning.asset");

            var root = new GameObject("PF_Zero") { layer = GameLayers.Player };
            var view = new GameObject("View") { layer = GameLayers.Player };
            view.transform.SetParent(root.transform, false);
            var sr = view.AddComponent<SpriteRenderer>();
            sr.sprite = v.idle.frames[0];
            sr.sortingLayerName = "Actors";
            var animator = view.AddComponent<SpriteAnimator>();
            var box = root.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.9f, 2f);
            box.offset = Vector2.up;
            root.AddComponent<CharacterMotor2D>();
            root.AddComponent<PlayerInputReader>();
            root.AddComponent<Health>().Configure(Team.Player, HeroHealth);
            root.AddComponent<PlayerController>().Configure(tuning, v, animator, true);
            root.AddComponent<PlayerEffects>().Configure(
                BuildEffect("DashDust", Clip("DashDust", Dust, 0, 5, 14, false, 0, "FX")),
                BuildEffect("DashPuff", Clip("DashPuff", Dust, 6, 9, 12, false, 0, "FX")));
            root.GetComponent<PlayerEffects>().ConfigureWeapons(
                // The blade trails behind the shoulder and sweeps around the body, so it is drawn behind it.
                Overlay(view, "Blade", "Actors", -1),
                Overlay(view, "Charge Glow", "FX", 1),
                Clip("ChargeBuilding", ChargeGlow, 0, 5, 20, true, 0, "FX"),
                Clip("ChargeFull", ChargeGlow, 6, 11, 20, true, 0, "FX"));
            root.GetComponent<PlayerEffects>().ConfigureGlow(ChargeGlowHeight / PixelsPerUnit, LowChargeGlowHeight / PixelsPerUnit);
            root.GetComponent<PlayerEffects>().ConfigureGun(Overlay(view, "Buster Shot", "Actors", 1));
            root.AddComponent<BusterLauncher>().Configure(
                BuildShot("Normal", Clip("BusterShot_Normal", Bullets, 0, 2, 15, true, 0, "FX")),
                BuildShot("Semi", Clip("BusterShot_Semi", Bullets, 5, 12, 20, true, 4, "FX")),
                BuildShot("Full", Clip("BusterShot_Full", Bullets, 13, 20, 20, true, 5, "FX")));
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, Out + "Prefabs/PF_Zero.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        /// <summary>Fills in the sword and gun animations for every posture.</summary>
        static void BuildWeaponVisuals(PlayerVisuals v)
        {
            // Lengths in frames of the original are from the Zero 3 decompilation; crouching attacks are not in it.
            var slash = v.saberSlash;
            slash.run = Swing("ZSaberRunSlash", Fill("Zero_ZSaberRunSlash", SaberRun, 18, true, 1, Enumerable.Range(0, 11).ToArray()));
            slash.dash = Swing("ZSaberDashSlash", Clip("ZSaberDashSlash", Saber, 36, 43, Fps(8, 20), false));
            slash.rise = slash.fall = Attack("ZSaberAirSlash", 28, 35, 2, 1, 4, 8);
            slash.wall = Swing("ZSaberWallSlash", Clip("ZSaberWallSlash", Saber, 46, 53, Fps(8, 24), false));
            slash.ladder = Swing("ZSaberLadderSlash", Clip("ZSaberLadderSlash", Saber, 54, 60, Fps(7, 24), false));
            slash.crouch = Swing("ZSaberCrouchSlash", Clip("ZSaberCrouchSlash", Saber, 61, 68, 24, false));
            v.runSlashBlade = Clip("ZSaberRunSlashBlade", SaberBlade, 0, 6, Fps(7, 18), false, 0, "FX");
            var running = AssetDatabase.LoadAllAssetsAtPath(SaberRun).OfType<Sprite>().ToDictionary(s => s.name);
            v.runSlashGrips = RunHiltHeights.Select((height, i) => new HandGrip
            {
                body = running["SPR_Zero_ZSaber_02_" + i],
                offset = new Vector2(-RunHiltBehind, height) / PixelsPerUnit,
            }).ToArray();

            var charged = v.saberCharged;
            charged.stand = Swing("ZSaberCharged", Clip("ZSaberCharged", SaberCharge, 0, 10, Fps(11, 26), false));
            charged.crouch = Swing("ZSaberChargedCrouch", Clip("ZSaberChargedCrouch", SaberCharge, 69, 79, Fps(11, 26), false));
            charged.rise = charged.fall = Swing("ZSaberChargedAir", Clip("ZSaberChargedAir", SaberCharge, 11, 17, Fps(7, 18), false));
            charged.wall = Swing("ZSaberChargedWall", Clip("ZSaberChargedWall", SaberCharge, 18, 26, Fps(9, 28), false));
            charged.ladder = Swing("ZSaberChargedLadder", Clip("ZSaberChargedLadder", SaberCharge, 51, 58, Fps(8, 28), false));

            var shot = v.busterShot;
            shot.stand = Clip("BusterStand", Buster, 0, 2, 15, false);
            // Which sprite belongs to which pose was settled by matching each one against the base sheet.
            // Shaped like the run clip, lead-in included, so the two can change places mid-stride.
            shot.run = Fill("Zero_BusterRun", Buster, 18, true, 1, new[] { 41 }.Concat(Enumerable.Range(13, 10)).ToArray());
            shot.crouch = Clip("BusterCrouch", Buster, 44, 46, 15, false);
            // Shaped like the dash clip, for the same reason.
            shot.dash = Clip("BusterDash", Buster, 23, 27, 20, true, 1);
            // The sheet has one pose in the air, with the hair of a fall; it serves the way up as well.
            shot.rise = shot.fall = Clip("BusterAir", Buster, 6, 9, 15, true);
            shot.wall = Fill("Zero_BusterWall", Buster, 15, false, 0, new[] { 30, 31, 32, 33, 47 });
            // Sprites 37 to 40 hang from a bar, which the game does not have yet.
            shot.ladder = Clip("BusterLadder", Buster, 34, 36, 15, false);

            // The sheet draws the hero's bare fist; the gun is a sprite of its own laid over it.
            v.busterGun = Clip("BusterGun", Buster, 3, 5, 15, false);
            var sheet = AssetDatabase.LoadAllAssetsAtPath(Buster).OfType<Sprite>().ToDictionary(s => s.name);
            v.busterGrips = Enumerable.Range(0, GunGrips.GetLength(0)).Select(i => new HandGrip
            {
                body = sheet["SPR_Zero_BusterShot_" + GunGrips[i, 0]],
                offset = new Vector2(GunGrips[i, 1], GunGrips[i, 2]) / PixelsPerUnit,
                // A hand behind the pivot is the one that shoots away from a wall.
                reversed = GunGrips[i, 1] < 0,
            }).ToArray();

            // Pixels forward and up from the feet, as in the original; the crouching one is an estimate.
            var muzzle = v.busterMuzzle;
            muzzle.stand = new Vector2(30f, 21f) / PixelsPerUnit;
            muzzle.run = new Vector2(32f, 18f) / PixelsPerUnit;
            muzzle.dash = new Vector2(36f, 16f) / PixelsPerUnit;
            muzzle.rise = muzzle.fall = new Vector2(30f, 22f) / PixelsPerUnit;
            muzzle.wall = new Vector2(27f, 18f) / PixelsPerUnit;
            muzzle.ladder = new Vector2(27f, 17f) / PixelsPerUnit;
            muzzle.crouch = new Vector2(30f, 14f) / PixelsPerUnit;
        }

        /// <summary>Fills in the Triple Rod: three reaches of thrust on the ground, one in the air, and the spin.</summary>
        static void BuildTripleRod(RodVisuals rod)
        {
            // Read off the sheet row by row. Its last two sprites of the first forward thrust are not cut out.
            var first = new AimSet<SpriteClip>
            {
                forward = Rod("TripleRod_Forward1", TripleRod, 21, 28),
                upForward = Rod("TripleRod_UpForward1", TripleRod, 40, 49),
                up = RodOf("TripleRod_Up1", TripleRod, 61, 62, 63, 64, 65, 66, 67, 68, 162, 163),
                downForward = Rod("TripleRod_DownForward1", TripleRod, 0, 9),
            };
            var second = new AimSet<SpriteClip>
            {
                forward = Rod("TripleRod_Forward2", TripleRod, 29, 33),
                upForward = Rod("TripleRod_UpForward2", TripleRod, 50, 54),
                up = Rod("TripleRod_Up2", TripleRod, 69, 73),
                downForward = Rod("TripleRod_DownForward2", TripleRod, 10, 14),
            };
            var third = new AimSet<SpriteClip>
            {
                forward = Rod("TripleRod_Forward3", TripleRod, 34, 39),
                upForward = Rod("TripleRod_UpForward3", TripleRod, 55, 60),
                up = Rod("TripleRod_Up3", TripleRod, 74, 79),
                downForward = Rod("TripleRod_DownForward3", TripleRod, 15, 20),
            };
            rod.ground = new[] { first, second, third };
            rod.chainKeepsAim = true;
            rod.air = new AimSet<SpriteClip>
            {
                forward = Rod("TripleRod_AirForward", TripleRod, 101, 107),
                upForward = Rod("TripleRod_AirUpForward", TripleRod, 108, 114),
                up = Rod("TripleRod_AirUp", TripleRod, 115, 121),
                downForward = Rod("TripleRod_AirDownForward", TripleRod, 91, 100),
                down = Rod("TripleRod_AirDown", TripleRod, 80, 90),
            };
            rod.wall = Rod("TripleRod_Wall", TripleRod, 122, 129);
            rod.ladder = Rod("TripleRod_Ladder", TripleRod, 130, 137);
            rod.chargedGround = new AimSet<SpriteClip> { forward = Rod("TripleRod_Spin", TripleRod, 138, 143) };
            rod.chargedAir = new AimSet<SpriteClip> { forward = Rod("TripleRod_AirSpin", TripleRod, 144, 149) };
            rod.chargedWall = Rod("TripleRod_WallSpin", TripleRod, 150, 155);
            rod.chargedLadder = Rod("TripleRod_LadderSpin", TripleRod, 156, 161);
        }

        /// <summary>Fills in the Recoil Rod: a thrust with each arm in turn, and the charged thrust.</summary>
        static void BuildRecoilRod(RodVisuals rod)
        {
            var one = new AimSet<SpriteClip>
            {
                forward = Rod("RecoilRod_Forward1", RecoilRod, 0, 6, 18),
                upForward = Rod("RecoilRod_UpForward1", RecoilRod, 28, 35, 18),
                downForward = Rod("RecoilRod_DownForward1", RecoilRod, 21, 27, 18),
            };
            var other = new AimSet<SpriteClip>
            {
                forward = Rod("RecoilRod_Forward2", RecoilRod, 7, 14, 20),
                upForward = Rod("RecoilRod_UpForward2", RecoilRod, 36, 40, 20),
                downForward = Rod("RecoilRod_DownForward2", RecoilRod, 15, 20, 16),
            };
            // Lengths in frames are from the Zero 3 decompilation; the next thrust starts from frame 14 of 18.
            rod.ground = new[] { one, other };
            rod.chainPoint = 14f / 18f;
            rod.air = new AimSet<SpriteClip>
            {
                forward = Rod("RecoilRod_AirForward", RecoilRod, 79, 85, 18),
                upForward = Rod("RecoilRod_AirUpForward", RecoilRod, 86, 92, 18),
                downForward = Rod("RecoilRod_AirDownForward", RecoilRod, 93, 99, 18),
            };
            rod.wall = Rod("RecoilRod_Wall", RecoilRod, 118, 123, 18);
            rod.ladder = Rod("RecoilRod_Ladder", RecoilRod, 133, 138, 18);
            rod.chargedGround = new AimSet<SpriteClip>
            {
                forward = Rod("RecoilRod_Charged", RecoilRod, 41, 50, 28),
                up = Rod("RecoilRod_ChargedUp", RecoilRod, 51, 59, 28),
                down = Rod("RecoilRod_ChargedDown", RecoilRod, 69, 78, 28),
            };
            rod.chargedAir = new AimSet<SpriteClip>
            {
                forward = Rod("RecoilRod_AirCharged", RecoilRod, 100, 107, 26),
                up = Rod("RecoilRod_AirChargedUp", RecoilRod, 108, 117, 28),
                down = Rod("RecoilRod_AirChargedDown", RecoilRod, 60, 68, 28),
            };
            rod.chargedWall = Rod("RecoilRod_WallCharged", RecoilRod, 124, 132, 28);
            rod.chargedLadder = Rod("RecoilRod_LadderCharged", RecoilRod, 139, 147, 28);
        }

        /// <summary>Saves a rod animation from a run of sprites. It plays once.</summary>
        /// <param name="originalFrames">Length in frames of the original, when known; otherwise the estimate is used.</param>
        static SpriteClip Rod(string name, string sheet, int first, int last, int originalFrames = 0) =>
            Clip(name, sheet, first, last, originalFrames > 0 ? Fps(last - first + 1, originalFrames) : RodFps, false);

        /// <summary>Saves a rod animation from sprites in any order. It plays once.</summary>
        static SpriteClip RodOf(string name, string sheet, params int[] indices) =>
            Fill("Zero_" + name, sheet, RodFps, false, 0, indices);

        /// <summary>Speed that plays a number of sprites in the time the original took, given in its frames.</summary>
        static float Fps(int sprites, int originalFrames) => sprites * OriginalFps / originalFrames;

        /// <summary>Saves a sword swing that shows its animation but hits nothing yet.</summary>
        static AttackMove Swing(string name, SpriteClip clip)
        {
            var move = LoadOrCreate<AttackMove>(Out + "AttackData/SO_AttackData_" + name + ".asset");
            move.clip = clip;
            move.activeFrames = new Vector2Int(-1, -1);
            EditorUtility.SetDirty(move);
            return move;
        }

        /// <summary>Adds a hidden extra sprite to the hero, for an animation drawn over the body.</summary>
        static SpriteAnimator Overlay(GameObject view, string name, string sortingLayer, int order)
        {
            var go = new GameObject(name) { layer = GameLayers.Player };
            go.transform.SetParent(view.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = order;
            sr.enabled = false;
            return go.AddComponent<SpriteAnimator>();
        }

        /// <summary>Saves a prefab of one kind of Buster Shot.</summary>
        static Projectile BuildShot(string name, SpriteClip clip)
        {
            var go = new GameObject("PF_FX_BusterShot_" + name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = clip.frames[0];
            sr.sortingLayerName = "FX";
            go.AddComponent<SpriteAnimator>();
            go.AddComponent<Projectile>().Configure(clip);
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, Out + "Prefabs/PF_FX_BusterShot_" + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab.GetComponent<Projectile>();
        }

        /// <summary>Saves a prefab that plays a clip once and disappears.</summary>
        static OneShotEffect BuildEffect(string name, SpriteClip clip)
        {
            var go = new GameObject("PF_FX_" + name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = clip.frames[0];
            sr.sortingLayerName = "FX";
            go.AddComponent<SpriteAnimator>();
            go.AddComponent<OneShotEffect>().Configure(clip);
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, Out + "Prefabs/PF_FX_" + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab.GetComponent<OneShotEffect>();
        }

        /// <summary>Saves a room of plain blocks with the hero in it.</summary>
        static void BuildSandbox(GameObject playerPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var block = BlockSprite();
            var solid = new Color(0.28f, 0.33f, 0.45f);
            var soft = new Color(0.35f, 0.6f, 0.55f);

            Block(block, "Floor", -20, -5, 60, 5, solid, GameLayers.Ground);
            Block(block, "Wall Left", -20, 0, 2, 19, solid, GameLayers.Ground);
            Block(block, "Wall Right", 38, 0, 2, 19, solid, GameLayers.Ground);
            Block(block, "Step 1", 6, 0, 3, 2, solid, GameLayers.Ground);
            Block(block, "Step 2", 9, 0, 3, 4, solid, GameLayers.Ground);
            Block(block, "Shaft Left", 20, 4, 1, 9, solid, GameLayers.Ground);
            Block(block, "Shaft Right", 25, 0, 1, 13, solid, GameLayers.Ground);
            Block(block, "Platform 1", -10, 3, 5, 0.5f, soft, GameLayers.OneWay);
            Block(block, "Platform 2", -6, 6, 5, 0.5f, soft, GameLayers.OneWay);
            Ramp("Ramp", -17, 0, 4, 2, solid);
            Block(block, "Ramp Top", -13, 0, 3, 2, solid, GameLayers.Ground);
            Block(block, "Moving Platform", 28, 4, 3, 0.5f, new Color(0.85f, 0.7f, 0.3f), GameLayers.OneWay)
                .AddComponent<MovingPlatform>().Configure(3f, 0.6f, Vector2.zero, Vector2.right * 6f, new Vector2(6f, 4f));
            foreach (float x in new[] { 15f, 30f, 33f }) Dummy(block, x);

            // Things to try the rarer actions on.
            var doorA = Marker(block, "Door A", 2.5f, 0, 1.5f, 2.5f, new Color(0.16f, 0.2f, 0.3f)).AddComponent<Door>();
            var doorB = Marker(block, "Door B", -12.25f, 2, 1.5f, 2.5f, new Color(0.16f, 0.2f, 0.3f)).AddComponent<Door>();
            doorA.Configure(doorB);
            doorB.Configure(doorA);
            Marker(block, "Ladder", 17, 0, 1, 6, new Color(0.45f, 0.4f, 0.3f)).AddComponent<Ladder>();
            Block(block, "Ladder Ledge", 16, 5.5f, 3, 0.5f, soft, GameLayers.OneWay);
            Marker(block, "Spikes", -5, 0, 2, 0.4f, new Color(0.8f, 0.25f, 0.3f)).AddComponent<DamageZone>();

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.transform.position = Vector3.zero;
            new GameObject("Sandbox Debug").AddComponent<SandboxDebug>().player = player.GetComponent<PlayerController>();

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.position = new Vector3(0, 3, -10);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = ViewHeight * 0.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.14f, 0.2f);
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<LevelCamera>().target = player.transform;
            Backdrop(cam);

            new GameObject("Global Light").AddComponent<Light2D>().lightType = Light2D.LightType.Global;
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        /// <summary>Adds the drifting grid behind the room: a far layer, a near layer and streaks of light on the near one (D-027).</summary>
        static void Backdrop(Camera cam)
        {
            const int farCell = 48, nearCell = 24, nearCellsPerTile = 4, streakLength = 28;
            const float pixel = 1f / 16f;
            const float minorLine = 0.45f;

            var far = PatternAsset("TILE_GridFar", farCell, farCell, (x, y) => x == 0 || y == 0 ? 1f : 0f, true);
            GridLayer("Grid Far", far, cam, new Color(0.17f, 0.36f, 0.47f, 0.5f), -30,
                farCell * pixel, farCell * pixel, 0.25f, new Vector2(5f, 3f) * pixel);

            int nearTile = nearCell * nearCellsPerTile;
            var near = PatternAsset("TILE_GridNear", nearTile, nearTile, (x, y) =>
                x == 0 || y == 0 ? 1f : x % nearCell == 0 || y % nearCell == 0 ? minorLine : 0f, true);
            var nearGrid = GridLayer("Grid Near", near, cam, new Color(0.29f, 0.65f, 0.76f, 0.75f), -20,
                nearTile * pixel, nearCell * pixel, 0.6f, new Vector2(11f, 7f) * pixel);

            var streak = PatternAsset("FX_GridPulse", streakLength, 1, (x, y) => (x + 1f) / streakLength, false);
            nearGrid.gameObject.AddComponent<GridPulses>().Configure(nearGrid, streak, new Color(0.75f, 0.95f, 1f, 0.8f), 7);
        }

        /// <summary>Adds one tiled grid that follows the camera.</summary>
        static ParallaxGrid GridLayer(string name, Sprite tile, Camera cam, Color color, int order,
            float tileSize, float lineSpacing, float depth, Vector2 drift)
        {
            var go = new GameObject(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = tile;
            sr.color = color;
            sr.sortingLayerName = "Background";
            sr.sortingOrder = order;
            sr.drawMode = SpriteDrawMode.Tiled;
            var grid = go.AddComponent<ParallaxGrid>();
            grid.Configure(cam, tileSize, lineSpacing, depth, drift);
            grid.Place();
            return grid;
        }

        /// <summary>Loads a white pattern at 16 pixels per unit, creating it when missing.</summary>
        /// <param name="name">File name without extension.</param>
        /// <param name="alpha">Opacity of each pixel, 0 to 1; x and y count from the lower left corner.</param>
        /// <param name="tiled">True for a tile with its pivot in the lower left corner; false for a streak with its pivot on the right end.</param>
        static Sprite PatternAsset(string name, int width, int height, System.Func<int, int, float> alpha, bool tiled)
        {
            string path = Out + name + ".png";
            if (!File.Exists(path))
            {
                var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha(x, y)));
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = 16;
                imp.filterMode = FilterMode.Point;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.alphaIsTransparency = true;
                var settings = new TextureImporterSettings();
                imp.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = tiled ? Vector2.zero : new Vector2(1f, 0.5f);
                // Tiled drawing needs the whole rectangle, not a mesh trimmed to the opaque pixels.
                settings.spriteMeshType = SpriteMeshType.FullRect;
                imp.SetTextureSettings(settings);
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Adds a block whose lower left corner is at x, y.</summary>
        static GameObject Block(Sprite sprite, string name, float x, float y, float w, float h, Color color, int layer)
        {
            var go = new GameObject(name) { layer = layer };
            go.transform.position = new Vector3(x + w * 0.5f, y + h * 0.5f, 0f);
            go.transform.localScale = new Vector3(w, h, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingLayerName = "Level";
            go.AddComponent<BoxCollider2D>().size = Vector2.one;
            return go;
        }

        /// <summary>Adds a coloured area that blocks nothing, drawn behind the level.</summary>
        static GameObject Marker(Sprite sprite, string name, float x, float y, float w, float h, Color color)
        {
            var go = Block(sprite, name, x, y, w, h, color, 0);
            go.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
            go.GetComponent<BoxCollider2D>().isTrigger = true;
            return go;
        }

        /// <summary>Adds a ramp rising to the right, whose lower left corner is at x, y.</summary>
        static void Ramp(string name, float x, float y, float w, float h, Color color)
        {
            var go = new GameObject(name) { layer = GameLayers.Ground };
            go.transform.position = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(w, h, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteAsset("SPR_Ramp", 64, (px, py) => py < px);
            sr.color = color;
            sr.sortingLayerName = "Level";
            go.AddComponent<PolygonCollider2D>().points = new[] { Vector2.zero, Vector2.one, Vector2.right };
        }

        /// <summary>Adds a practice target on the floor.</summary>
        static void Dummy(Sprite sprite, float x)
        {
            var go = Block(sprite, "Training Dummy", x, 0, 1, 2, new Color(0.8f, 0.45f, 0.3f), GameLayers.Enemy);
            go.AddComponent<Health>();
            go.AddComponent<TrainingDummy>();
        }

        /// <summary>The white square used for blocks.</summary>
        static Sprite BlockSprite() => SpriteAsset("SPR_Block", 16, (x, y) => true, 0.5f);

        /// <summary>Loads a white shape one unit in size, creating it when missing.</summary>
        /// <param name="name">File name without extension.</param>
        /// <param name="size">Width and height in pixels.</param>
        /// <param name="filled">Tells which pixels are white.</param>
        /// <param name="pivot">Pivot on both axes; 0 is the lower left corner.</param>
        static Sprite SpriteAsset(string name, int size, System.Func<int, int, bool> filled, float pivot = 0f)
        {
            string path = Out + name + ".png";
            if (!File.Exists(path))
            {
                var tex = new Texture2D(size, size);
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                        tex.SetPixel(x, y, filled(x, y) ? Color.white : Color.clear);
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = size;
                imp.filterMode = FilterMode.Point;
                var settings = new TextureImporterSettings();
                imp.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = Vector2.one * pivot;
                imp.SetTextureSettings(settings);
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Fills an attack from consecutive Z-Saber sprites.</summary>
        static AttackMove Attack(string name, int first, int last, int damage, int activeFrom, int activeTo, int chain)
        {
            var move = LoadOrCreate<AttackMove>(Out + "AttackData/SO_AttackData_" + name + ".asset");
            move.clip = Clip(name, Saber, first, last, 24, false);
            move.damage = damage;
            move.activeFrames = new Vector2Int(activeFrom, activeTo);
            move.chainFrame = chain;
            EditorUtility.SetDirty(move);
            return move;
        }

        /// <summary>Fills a clip from consecutive sprites of a sheet.</summary>
        static SpriteClip Clip(string name, string sheet, int first, int last, float fps, bool loop, int loopStart = 0, string owner = "Zero") =>
            Fill(owner + "_" + name, sheet, fps, loop, loopStart, Enumerable.Range(first, last - first + 1).ToArray());

        /// <summary>Fills a clip from sprites of the hero's base sheet, in any order.</summary>
        static SpriteClip ClipOf(string name, float fps, bool loop, params int[] indices) =>
            Fill("Zero_" + name, Basic, fps, loop, 0, indices);

        /// <summary>Writes the given sprites of a sheet into a clip asset.</summary>
        static SpriteClip Fill(string name, string sheet, float fps, bool loop, int loopStart, int[] indices)
        {
            var clip = LoadOrCreate<SpriteClip>(Out + "Animations/SO_Anim_" + name + ".asset");
            var prefix = Path.GetFileNameWithoutExtension(sheet) + "_";
            var sprites = AssetDatabase.LoadAllAssetsAtPath(sheet).OfType<Sprite>().ToDictionary(s => s.name);
            clip.frames = indices.Select(i => sprites[prefix + i]).ToArray();
            clip.fps = fps;
            clip.loop = loop;
            clip.loopStart = loopStart;
            EditorUtility.SetDirty(clip);
            return clip;
        }

        /// <summary>Loads an asset, creating it when missing, so its id never changes.</summary>
        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
