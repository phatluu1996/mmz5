using System;
using UnityEngine;

namespace MMZ5
{
    /// <summary>Hit points of an actor. Announces changes through events (Observer pattern).</summary>
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [Tooltip("Side this actor fights for.")]
        [SerializeField] Team team = Team.Enemy;

        [Tooltip("Hit points when full.")]
        [SerializeField, Min(1)] int max = 16;

        /// <summary>Hit points left.</summary>
        public int Current { get; private set; }

        /// <summary>Hit points when full.</summary>
        public int Max => max;

        /// <summary>True when no hit points are left.</summary>
        public bool Dead => Current <= 0;

        /// <summary>While true, hits are ignored.</summary>
        public bool Invulnerable { get; set; }

        /// <summary>Raised after every accepted hit.</summary>
        public event Action<DamageInfo> Damaged;

        /// <summary>Raised when the last hit point is lost.</summary>
        public event Action Died;

        void Awake() => Restore();

        /// <summary>Supplies data when the actor is built from code.</summary>
        public void Configure(Team newTeam, int newMax)
        {
            team = newTeam;
            max = newMax;
        }

        /// <summary>Refills all hit points.</summary>
        public void Restore() => Current = max;

        /// <inheritdoc/>
        public bool TakeDamage(DamageInfo info)
        {
            if (Dead || Invulnerable || info.Source == team) return false;
            Current = Mathf.Max(0, Current - info.Amount);
            Damaged?.Invoke(info);
            if (Dead) Died?.Invoke();
            return true;
        }
    }
}
