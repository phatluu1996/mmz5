using UnityEngine;

namespace MMZ5
{
    /// <summary>Plays a clip once, then removes itself. For dust, sparks and similar effects.</summary>
    [RequireComponent(typeof(SpriteAnimator))]
    public sealed class OneShotEffect : MonoBehaviour
    {
        [Tooltip("Animation to play. It must not loop.")]
        [SerializeField] SpriteClip clip;

        /// <summary>Shows the clip.</summary>
        SpriteAnimator animator;

        void Awake()
        {
            animator = GetComponent<SpriteAnimator>();
            animator.Play(clip, true);
        }

        void Update()
        {
            animator.Tick(Time.deltaTime);
            if (clip == null || animator.Finished) Destroy(gameObject);
        }

        /// <summary>Supplies the clip when the effect is built from code.</summary>
        public void Configure(SpriteClip newClip) => clip = newClip;

        /// <summary>Mirrors the effect.</summary>
        /// <param name="direction">-1 for left, 1 for right.</param>
        public void Face(int direction) => GetComponent<SpriteAnimator>().Face(direction);
    }
}
