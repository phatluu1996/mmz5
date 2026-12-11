using System.Collections.Generic;
using UnityEngine;

namespace MMZ5
{
    /// <summary>Damages everything inside an area, each target once per swing.</summary>
    public sealed class MeleeHitbox
    {
        /// <summary>Targets already hit by the current swing.</summary>
        readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();

        /// <summary>Reused query results, to avoid allocations.</summary>
        readonly Collider2D[] buffer = new Collider2D[16];

        /// <summary>Side the attacker fights for.</summary>
        readonly Team team;

        /// <summary>Creates a hitbox.</summary>
        /// <param name="team">Side the attacker fights for.</param>
        public MeleeHitbox(Team team) => this.team = team;

        /// <summary>Starts a new swing, so every target can be hit again.</summary>
        public void BeginSwing() => struck.Clear();

        /// <summary>Hits everything inside the area.</summary>
        /// <param name="origin">The attacker's feet in world space.</param>
        /// <param name="facing">-1 for left, 1 for right.</param>
        /// <param name="area">Box relative to the feet, facing right.</param>
        /// <param name="damage">Hit points to remove.</param>
        public void Strike(Vector2 origin, int facing, Rect area, int damage)
        {
            var center = origin + new Vector2(area.center.x * facing, area.center.y);
            int count = Physics2D.OverlapBox(center, area.size, 0f, new ContactFilter2D { useTriggers = true }, buffer);
            for (int i = 0; i < count; i++)
            {
                var target = buffer[i].GetComponentInParent<IDamageable>();
                if (target == null || struck.Contains(target)) continue;
                if (target.TakeDamage(new DamageInfo(damage, facing, team))) struck.Add(target);
            }
        }
    }
}
