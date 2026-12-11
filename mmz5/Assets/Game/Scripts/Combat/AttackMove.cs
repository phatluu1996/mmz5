using UnityEngine;

namespace MMZ5
{
    /// <summary>Data for one sword swing.</summary>
    [CreateAssetMenu(menuName = "MMZ5/Attack Move")]
    public sealed class AttackMove : ScriptableObject
    {
        [Tooltip("Animation of the swing.")]
        public SpriteClip clip;

        [Tooltip("Hit points removed from each target.")]
        [Min(1)] public int damage = 2;

        [Tooltip("Hit area relative to the feet, facing right.")]
        public Rect area = new Rect(-0.2f, 0f, 3.2f, 2.8f);

        [Tooltip("First and last animation frame that hurt.")]
        public Vector2Int activeFrames = new Vector2Int(1, 3);

        [Tooltip("From this frame on, another press chains into the next swing.")]
        public int chainFrame = 4;

        /// <summary>True when the given animation frame can hurt.</summary>
        public bool IsActive(int frame) => frame >= activeFrames.x && frame <= activeFrames.y;
    }
}
