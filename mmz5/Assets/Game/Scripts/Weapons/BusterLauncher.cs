using System.Collections.Generic;
using UnityEngine;

namespace MMZ5
{
    /// <summary>Creates the Buster Shot's projectiles and keeps count of those still flying.</summary>
    [RequireComponent(typeof(PlayerController))]
    public sealed class BusterLauncher : MonoBehaviour, IShotLauncher
    {
        [Tooltip("Shot fired by a tap.")]
        [SerializeField] Projectile normalShot;

        [Tooltip("Shot fired at half charge.")]
        [SerializeField] Projectile semiShot;

        [Tooltip("Shot fired at full charge.")]
        [SerializeField] Projectile fullShot;

        /// <summary>Shots that have not disappeared yet.</summary>
        readonly List<Projectile> flying = new List<Projectile>();

        /// <summary>The hero, for the tuning.</summary>
        PlayerController player;

        /// <summary>Number of shots still flying.</summary>
        public int Flying
        {
            get
            {
                flying.RemoveAll(shot => shot == null);
                return flying.Count;
            }
        }

        /// <summary>Supplies data when the launcher is built from code.</summary>
        public void Configure(Projectile normal, Projectile semi, Projectile full)
        {
            normalShot = normal;
            semiShot = semi;
            fullShot = full;
        }

        /// <inheritdoc/>
        public bool TryFire(ChargeLevel level, Vector2 origin, int direction)
        {
            if (player == null) player = GetComponent<PlayerController>();
            var tuning = player.Tuning;
            var prefab = level == ChargeLevel.Full ? fullShot : level == ChargeLevel.Semi ? semiShot : normalShot;
            if (prefab == null || Flying >= tuning.maxShots) return false;
            float speed = level == ChargeLevel.Full ? tuning.fullShotSpeed
                : level == ChargeLevel.Semi ? tuning.semiShotSpeed : tuning.shotSpeed;
            var shot = Instantiate(prefab, origin, Quaternion.identity);
            shot.Launch(new Vector2(direction * speed, 0f), tuning.shotLife);
            flying.Add(shot);
            return true;
        }
    }
}
