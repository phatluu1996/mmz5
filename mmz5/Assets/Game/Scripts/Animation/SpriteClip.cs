using UnityEngine;

namespace MMZ5
{
    /// <summary>A list of sprites with timing. Plain data, no Animator graph needed.</summary>
    [CreateAssetMenu(menuName = "MMZ5/Sprite Clip")]
    public sealed class SpriteClip : ScriptableObject
    {
        [Tooltip("Sprites in playing order.")]
        public Sprite[] frames = new Sprite[0];

        [Tooltip("Sprites shown per second.")]
        [Min(1f)] public float fps = 15f;

        [Tooltip("Repeat when the last sprite has been shown.")]
        public bool loop = true;

        [Tooltip("Sprite to return to when looping; earlier ones play once as a lead-in.")]
        public int loopStart;

        /// <summary>Seconds needed to show every sprite once.</summary>
        public float Length => frames.Length / fps;

        /// <summary>Finds the sprite to show.</summary>
        /// <param name="time">Seconds since the clip started.</param>
        /// <returns>Index into <see cref="frames"/>.</returns>
        public int FrameAt(float time)
        {
            int frame = Mathf.FloorToInt(time * fps + 0.0001f);
            if (frame < frames.Length) return frame;
            if (!loop) return Mathf.Max(0, frames.Length - 1);
            int span = Mathf.Max(1, frames.Length - loopStart);
            return loopStart + (frame - frames.Length) % span;
        }
    }
}
