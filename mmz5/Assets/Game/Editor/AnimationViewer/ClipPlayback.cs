using UnityEngine;

namespace MMZ5.EditorTools
{
    /// <summary>The clock of the Animation Viewer: where in a clip the preview is. It asks the clip itself which sprite that is, so the preview matches the game.</summary>
    public sealed class ClipPlayback
    {
        /// <summary>Seconds since the clip started.</summary>
        public float Time { get; private set; }

        /// <summary>True while the preview runs by itself.</summary>
        public bool Playing { get; private set; }

        /// <summary>How fast the preview runs; 1 is the speed of the game.</summary>
        public float Speed { get; set; } = 1f;

        /// <summary>Index of the sprite to show.</summary>
        public int Frame(SpriteClip clip) => clip == null || clip.frames.Length == 0 ? 0 : clip.FrameAt(Time);

        /// <summary>Starts over from the first sprite, running.</summary>
        public void Restart()
        {
            Time = 0f;
            Playing = true;
        }

        /// <summary>Starts or stops the preview. A clip that has ended starts over.</summary>
        public void Toggle(SpriteClip clip)
        {
            if (!Playing && clip != null && !clip.loop && Time >= clip.Length) Time = 0f;
            Playing = !Playing;
        }

        /// <summary>Stops on a sprite.</summary>
        /// <param name="frame">Index of the sprite; clamped to the clip.</param>
        public void Seek(SpriteClip clip, int frame)
        {
            Playing = false;
            if (clip == null || clip.frames.Length == 0) return;
            Time = Mathf.Clamp(frame, 0, clip.frames.Length - 1) / clip.fps;
        }

        /// <summary>Moves the preview on. A clip that does not loop stops on its last sprite.</summary>
        /// <param name="dt">Real seconds that passed.</param>
        public void Advance(SpriteClip clip, float dt)
        {
            if (!Playing || clip == null) return;
            Time += dt * Speed;
            if (clip.loop || Time < clip.Length) return;
            Time = clip.Length;
            Playing = false;
        }
    }
}
