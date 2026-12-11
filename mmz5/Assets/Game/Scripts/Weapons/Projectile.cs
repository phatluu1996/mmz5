using UnityEngine;

namespace MMZ5
{
    /// <summary>A shot that flies straight and disappears after a while. It does not hurt anything yet.</summary>
    [RequireComponent(typeof(SpriteAnimator))]
    public sealed class Projectile : MonoBehaviour
    {
        [Tooltip("Animation of the shot. Sprites before its loop start play once as it forms.")]
        [SerializeField] SpriteClip clip;

        /// <summary>Shows the shot.</summary>
        SpriteAnimator animator;

        /// <summary>Speed in units per second.</summary>
        Vector2 velocity;

        /// <summary>Seconds left before the shot disappears.</summary>
        float life;

        void FixedUpdate() => Step(Time.fixedDeltaTime);

        /// <summary>Supplies data when the shot is built from code.</summary>
        public void Configure(SpriteClip newClip) => clip = newClip;

        /// <summary>Sends the shot on its way.</summary>
        /// <param name="newVelocity">Speed in units per second.</param>
        /// <param name="seconds">How long the shot lasts.</param>
        public void Launch(Vector2 newVelocity, float seconds)
        {
            velocity = newVelocity;
            life = seconds;
            animator = GetComponent<SpriteAnimator>();
            animator.Face(velocity.x < 0f ? -1 : 1);
            animator.Play(clip, true);
        }

        /// <summary>Advances the shot by one step.</summary>
        /// <param name="dt">Step length in seconds.</param>
        public void Step(float dt)
        {
            if (animator == null) return;
            transform.position += (Vector3)(velocity * dt);
            animator.Tick(dt);
            life -= dt;
            if (life > 0f) return;
            if (Application.isPlaying) Destroy(gameObject);
            else DestroyImmediate(gameObject);
        }
    }
}
