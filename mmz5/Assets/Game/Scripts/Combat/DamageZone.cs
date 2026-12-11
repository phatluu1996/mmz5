using UnityEngine;

namespace MMZ5
{
    /// <summary>Hurts the hero for as long as he stands inside an area, such as spikes.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class DamageZone : MonoBehaviour
    {
        [Tooltip("Hit points removed by each hit.")]
        [SerializeField, Min(1)] int damage = 4;

        /// <summary>Reused query results, to avoid allocations.</summary>
        readonly Collider2D[] buffer = new Collider2D[8];

        /// <summary>The area that hurts.</summary>
        BoxCollider2D area;

        void FixedUpdate() => Step();

        /// <summary>Supplies data when the zone is built from code.</summary>
        public void Configure(int newDamage) => damage = newDamage;

        /// <summary>Hits everything inside the area. Targets decide whether the hit counts.</summary>
        public void Step()
        {
            if (area == null) area = GetComponent<BoxCollider2D>();
            var bounds = area.bounds;
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = 1 << GameLayers.Player, useTriggers = true };
            int count = Physics2D.OverlapBox(bounds.center, bounds.size, 0f, filter, buffer);
            for (int i = 0; i < count; i++)
            {
                var target = buffer[i].GetComponentInParent<IDamageable>();
                if (target == null) continue;
                // Push the victim away from the middle of the zone.
                int direction = buffer[i].bounds.center.x >= bounds.center.x ? 1 : -1;
                target.TakeDamage(new DamageInfo(damage, direction, Team.Enemy));
            }
        }
    }
}
