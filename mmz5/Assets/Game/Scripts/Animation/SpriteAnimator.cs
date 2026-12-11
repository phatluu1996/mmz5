using UnityEngine;

namespace MMZ5
{
    /// <summary>Shows a <see cref="SpriteClip"/> on a sprite renderer.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteAnimator : MonoBehaviour
    {
        /// <summary>Cached renderer; read it through <see cref="View"/>.</summary>
        SpriteRenderer view;

        /// <summary>Seconds since the clip started.</summary>
        float time;

        /// <summary>True when the clip plays from its last sprite to its first.</summary>
        bool reversed;

        /// <summary>The clip being shown.</summary>
        public SpriteClip Clip { get; private set; }

        /// <summary>While true, <see cref="Tick"/> does not advance the clip.</summary>
        public bool Paused { get; set; }

        /// <summary>Index of the sprite being shown.</summary>
        public int Frame
        {
            get
            {
                if (Clip == null) return 0;
                int frame = Clip.FrameAt(time);
                return reversed ? Clip.frames.Length - 1 - frame : frame;
            }
        }

        /// <summary>True when a clip that does not loop has ended.</summary>
        public bool Finished => Clip != null && !Clip.loop && time >= Clip.Length;

        /// <summary>How far through the clip playback is, from 0 to 1.</summary>
        public float Progress => Clip == null || Clip.Length <= 0f ? 1f : Mathf.Clamp01(time / Clip.Length);

        /// <summary>Opacity of the sprite, from 0 to 1.</summary>
        public float Alpha
        {
            set
            {
                var color = View.color;
                color.a = value;
                View.color = color;
            }
        }

        /// <summary>The renderer, looked up on first use.</summary>
        SpriteRenderer View => view != null ? view : view = GetComponent<SpriteRenderer>();

        /// <summary>Starts a clip. Does nothing when it is already playing that way, unless restarted.</summary>
        /// <param name="clip">Clip to show; null is ignored.</param>
        /// <param name="restart">Start over even when the clip is already playing.</param>
        /// <param name="reverse">Play from the last sprite to the first. Meant for clips that do not loop.</param>
        public void Play(SpriteClip clip, bool restart = false, bool reverse = false)
        {
            if (clip == null || (clip == Clip && reverse == reversed && !restart)) return;
            Clip = clip;
            reversed = reverse;
            time = 0f;
            Show();
        }

        /// <summary>Changes to a clip of the same shape without losing the place, such as running to running while shooting.</summary>
        /// <param name="clip">Clip to show; null is ignored.</param>
        public void Swap(SpriteClip clip)
        {
            if (clip == null) return;
            Clip = clip;
            reversed = false;
            Show();
        }

        /// <summary>Starts a clip as if it had already been playing for some time.</summary>
        /// <param name="clip">Clip to show; null is ignored.</param>
        /// <param name="elapsed">Seconds the clip is taken to have played.</param>
        /// <param name="reverse">Play from the last sprite to the first.</param>
        public void Resume(SpriteClip clip, float elapsed, bool reverse = false)
        {
            if (clip == null) return;
            Play(clip, true, reverse);
            time = elapsed;
            Show();
        }

        /// <summary>Advances the clip. Called by the owner, so it stays in step with gameplay.</summary>
        /// <param name="dt">Step length in seconds.</param>
        public void Tick(float dt)
        {
            if (Clip == null || Paused) return;
            time += dt;
            Show();
        }

        /// <summary>Mirrors the sprite.</summary>
        /// <param name="direction">-1 for left, 1 for right.</param>
        public void Face(int direction) => View.flipX = direction < 0;

        /// <summary>Puts the current sprite on the renderer.</summary>
        void Show()
        {
            if (Clip.frames.Length > 0) View.sprite = Clip.frames[Frame];
        }
    }
}
