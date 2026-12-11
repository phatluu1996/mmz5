using UnityEngine;

namespace MMZ5
{
    /// <summary>A doorway the hero walks into to come out of another one.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Door : MonoBehaviour
    {
        [Tooltip("Where this door leads.")]
        [SerializeField] Door destination;

        /// <summary>Where this door leads, or null when it leads nowhere.</summary>
        public Door Destination => destination;

        /// <summary>Where the hero's feet are when standing in the doorway.</summary>
        public Vector2 Entrance
        {
            get
            {
                var bounds = GetComponent<BoxCollider2D>().bounds;
                return new Vector2(bounds.center.x, bounds.min.y);
            }
        }

        /// <summary>Supplies data when the door is built from code.</summary>
        public void Configure(Door newDestination) => destination = newDestination;
    }
}
