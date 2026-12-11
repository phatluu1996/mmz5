using System.Collections.Generic;
using UnityEngine;

namespace MMZ5
{
    /// <summary>Adds effects to what the hero does, without the hero knowing (Observer pattern).</summary>
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerEffects : MonoBehaviour
    {
        /// <summary>Seconds between the small puffs left behind during a dash.</summary>
        const float DashPuffInterval = 0.15f;

        /// <summary>How far behind the hero a puff appears, in units.</summary>
        const float PuffBehind = 0.5f;

        /// <summary>How far above the ground a puff appears, in units. Its sprite is centred, so this rests it on the floor.</summary>
        const float PuffHeight = 0.25f;

        /// <summary>Seconds the sprite stays shown, then hidden, while blinking.</summary>
        const float BlinkInterval = 0.05f;

        [Tooltip("Burst of dust kicked up where a dash starts.")]
        [SerializeField] OneShotEffect dashDust;

        [Tooltip("Small round puff left on the ground behind the hero while dashing.")]
        [SerializeField] OneShotEffect dashPuff;

        [Tooltip("Draws the blade of the running slash over the hero.")]
        [SerializeField] SpriteAnimator blade;

        [Tooltip("Draws the glow of a charging weapon.")]
        [SerializeField] SpriteAnimator chargeGlow;

        [Tooltip("Glow while the charge is building.")]
        [SerializeField] SpriteClip chargingGlow;

        [Tooltip("Glow once the charge is full.")]
        [SerializeField] SpriteClip chargedGlow;

        [Tooltip("Height of the middle of the charge glow above the feet, in units.")]
        [SerializeField] float glowHeight = 1.5f;

        [Tooltip("Height of the middle of the charge glow while crouching or dashing, in units.")]
        [SerializeField] float lowGlowHeight = 1f;

        [Tooltip("Draws the Buster Shot in the hero's hand.")]
        [SerializeField] SpriteAnimator gun;

        /// <summary>Grip of the gun and of the blade for each sprite of the hero that holds one.</summary>
        readonly Dictionary<Sprite, HandGrip> grips = new Dictionary<Sprite, HandGrip>();

        /// <summary>Number of shots the gun overlay has already shown.</summary>
        int shotsShown;

        /// <summary>The hero being watched.</summary>
        PlayerController player;

        /// <summary>The hero's sprite, hidden and shown to blink.</summary>
        SpriteRenderer view;

        /// <summary>Clip the blade overlay is showing.</summary>
        SpriteClip bladeShown;

        /// <summary>Clip the charge glow is showing.</summary>
        SpriteClip glowShown;

        /// <summary>Seconds since the last puff of dust.</summary>
        float dustTimer;

        /// <summary>True while a grounded dash was going on in the previous step.</summary>
        bool wasDashing;

        /// <summary>Seconds spent blinking.</summary>
        float blinkTimer;

        void Awake() => Initialize();

        void OnDestroy()
        {
            if (player != null) player.Stepped -= OnStepped;
        }

        /// <summary>Supplies prefabs when the hero is built from code.</summary>
        public void Configure(OneShotEffect newDashDust, OneShotEffect newDashPuff)
        {
            dashDust = newDashDust;
            dashPuff = newDashPuff;
        }

        /// <summary>Supplies the weapon effects when the hero is built from code.</summary>
        public void ConfigureWeapons(SpriteAnimator newBlade, SpriteAnimator newGlow, SpriteClip charging, SpriteClip charged)
        {
            blade = newBlade;
            chargeGlow = newGlow;
            chargingGlow = charging;
            chargedGlow = charged;
        }

        /// <summary>Supplies where the charge glow sits when the hero is built from code.</summary>
        /// <param name="height">Height of its middle above the feet, in units.</param>
        /// <param name="lowHeight">The same while crouching or dashing.</param>
        public void ConfigureGlow(float height, float lowHeight)
        {
            glowHeight = height;
            lowGlowHeight = lowHeight;
        }

        /// <summary>Supplies the sprite that draws the gun when the hero is built from code.</summary>
        public void ConfigureGun(SpriteAnimator newGun) => gun = newGun;

        /// <summary>Starts listening to the hero. Safe to call more than once.</summary>
        public void Initialize()
        {
            if (player != null) return;
            player = GetComponent<PlayerController>();
            player.Stepped += OnStepped;
        }

        /// <summary>Runs after each step of the hero.</summary>
        void OnStepped(float dt)
        {
            LeaveDashDust(dt);
            Overlay(blade, player.Weapons.Blade, ref bladeShown, dt);
            Overlay(chargeGlow, GlowClip(), ref glowShown, dt);
            PlaceBlade();
            PlaceGlow();
            HoldGun(dt);
            Blink(dt);
        }

        /// <summary>Kicks up a burst where a grounded dash starts, then drops small puffs behind at a steady rhythm.</summary>
        void LeaveDashDust(float dt)
        {
            bool dashing = player.Machine.Current == player.Dash && player.Motor.Grounded;
            bool started = dashing && !wasDashing;
            wasDashing = dashing;
            if (!dashing || started)
            {
                dustTimer = 0f;
                if (started) Spawn(dashDust, transform.position);
                return;
            }
            dustTimer += dt;
            if (dustTimer < DashPuffInterval) return;
            dustTimer -= DashPuffInterval;
            Spawn(dashPuff, transform.position + new Vector3(-player.Facing * PuffBehind, PuffHeight, 0f));
        }

        /// <summary>The glow that fits the charge gathered so far, or null.</summary>
        SpriteClip GlowClip()
        {
            var weapons = player.Weapons;
            if (weapons.ChargeTime < player.Tuning.chargeGlowDelay) return null;
            return weapons.Charge == ChargeLevel.Full ? chargedGlow : chargingGlow;
        }

        /// <summary>Keeps the hilt of the running slash's blade on the hero's hand, sprite by sprite.</summary>
        void PlaceBlade()
        {
            if (blade == null || bladeShown == null || !TryGrip(out var grip)) return;
            blade.transform.localPosition = new Vector3(grip.offset.x * player.Facing, grip.offset.y, 0f);
            blade.Face(player.Facing);
        }

        /// <summary>Finds where a weapon sits on the sprite the hero is showing.</summary>
        /// <returns>False when the sprite holds no weapon.</returns>
        bool TryGrip(out HandGrip grip)
        {
            if (view == null) view = player.Animator.GetComponent<SpriteRenderer>();
            if (grips.Count == 0)
            {
                foreach (var entry in player.Visuals.busterGrips)
                    if (entry.body != null) grips[entry.body] = entry;
                foreach (var entry in player.Visuals.runSlashGrips)
                    if (entry.body != null) grips[entry.body] = entry;
            }
            grip = default;
            return view.sprite != null && grips.TryGetValue(view.sprite, out grip);
        }

        /// <summary>Centres the charge glow on the hero's body, lower when the body is low.</summary>
        void PlaceGlow()
        {
            if (chargeGlow == null || glowShown == null || glowShown.frames[0] == null) return;
            var posture = player.Posture;
            bool low = posture == Posture.Crouch || posture == Posture.Dash;
            // The sprite's own middle is taken off, so the height holds wherever its pivot is.
            Vector2 middle = glowShown.frames[0].bounds.center;
            chargeGlow.transform.localPosition = new Vector3(-middle.x, (low ? lowGlowHeight : glowHeight) - middle.y, 0f);
        }

        /// <summary>Draws the gun in the hero's hand while a shooting pose shows, following the hand sprite by sprite.</summary>
        void HoldGun(float dt)
        {
            if (gun == null) return;
            var weapons = player.Weapons;
            var clip = player.Visuals.busterGun;
            var renderer = gun.GetComponent<SpriteRenderer>();
            HandGrip grip = default;
            bool held = clip != null && weapons.Shooting && TryGrip(out grip);
            renderer.enabled = held;
            if (!held) return;
            // Every shot shows its flash again.
            if (weapons.ShotsFired != shotsShown || gun.Clip != clip)
            {
                shotsShown = weapons.ShotsFired;
                gun.Play(clip, true);
            }
            else gun.Tick(dt);
            gun.transform.localPosition = new Vector3(grip.offset.x * player.Facing, grip.offset.y, 0f);
            gun.Face(grip.reversed ? -player.Facing : player.Facing);
        }

        /// <summary>Keeps an extra animation on the hero showing the wanted clip, hidden when there is none.</summary>
        void Overlay(SpriteAnimator overlay, SpriteClip wanted, ref SpriteClip showing, float dt)
        {
            if (overlay == null) return;
            var renderer = overlay.GetComponent<SpriteRenderer>();
            if (wanted != showing)
            {
                showing = wanted;
                overlay.Play(wanted, true);
            }
            renderer.enabled = wanted != null;
            if (wanted == null) return;
            overlay.Tick(dt);
        }

        /// <summary>Creates an effect facing the way the hero does.</summary>
        void Spawn(OneShotEffect prefab, Vector3 position)
        {
            if (prefab != null) Instantiate(prefab, position, Quaternion.identity).Face(player.Facing);
        }

        /// <summary>Flickers the sprite while the hero cannot be hurt after a hit.</summary>
        void Blink(float dt)
        {
            if (view == null) view = player.Animator.GetComponent<SpriteRenderer>();
            blinkTimer = player.Invincible ? blinkTimer + dt : 0f;
            view.enabled = Mathf.Repeat(blinkTimer, BlinkInterval * 2f) < BlinkInterval;
        }
    }
}
