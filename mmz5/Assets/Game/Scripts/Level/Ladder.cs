using UnityEngine;

namespace MMZ5
{
    /// <summary>A ladder. Its trigger box is the climbable area.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Ladder : MonoBehaviour
    {
        /// <summary>The climbable area.</summary>
        Bounds Area => GetComponent<BoxCollider2D>().bounds;

        /// <summary>Horizontal centre, where the climber hangs.</summary>
        public float X => Area.center.x;

        /// <summary>Height at which the climber steps off the top.</summary>
        public float Top => Area.max.y;

        /// <summary>Height below which the climber lets go.</summary>
        public float Bottom => Area.min.y;
    }
}
