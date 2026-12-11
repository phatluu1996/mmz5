using System.Collections.Generic;
using UnityEngine;

namespace MMZ5.EditorTools
{
    /// <summary>Changes to the sprite list of a <see cref="SpriteClip"/>. Plain data work, no editor calls, so it can be tested.</summary>
    public static class ClipFrames
    {
        /// <summary>Lowest playing speed a clip may have, in sprites per second.</summary>
        public const float MinFps = 1f;

        /// <summary>Moves a sprite to another place in the order.</summary>
        /// <returns>True when the order changed.</returns>
        public static bool Move(SpriteClip clip, int from, int to)
        {
            if (!Has(clip, from) || !Has(clip, to) || from == to) return false;
            var list = new List<Sprite>(clip.frames);
            var sprite = list[from];
            list.RemoveAt(from);
            list.Insert(to, sprite);
            clip.frames = list.ToArray();
            return true;
        }

        /// <summary>Puts a sprite into the order.</summary>
        /// <param name="index">Place the sprite takes; later sprites move back. Clamped to the list.</param>
        public static void Insert(SpriteClip clip, int index, Sprite sprite)
        {
            var list = new List<Sprite>(clip.frames);
            list.Insert(Mathf.Clamp(index, 0, list.Count), sprite);
            clip.frames = list.ToArray();
        }

        /// <summary>Shows a sprite twice in a row, which holds it for twice as long.</summary>
        public static void Duplicate(SpriteClip clip, int index)
        {
            if (Has(clip, index)) Insert(clip, index + 1, clip.frames[index]);
        }

        /// <summary>Puts another sprite in a place of the order.</summary>
        public static void Replace(SpriteClip clip, int index, Sprite sprite)
        {
            if (Has(clip, index)) clip.frames[index] = sprite;
        }

        /// <summary>Takes a sprite out of the order. The last one stays, as a clip needs something to show.</summary>
        /// <returns>True when a sprite was removed.</returns>
        public static bool RemoveAt(SpriteClip clip, int index)
        {
            if (!Has(clip, index) || clip.frames.Length <= 1) return false;
            var list = new List<Sprite>(clip.frames);
            list.RemoveAt(index);
            clip.frames = list.ToArray();
            Clamp(clip);
            return true;
        }

        /// <summary>Brings the speed and the loop start back inside what the clip allows.</summary>
        public static void Clamp(SpriteClip clip)
        {
            clip.fps = Mathf.Max(MinFps, clip.fps);
            clip.loopStart = Mathf.Clamp(clip.loopStart, 0, Mathf.Max(0, clip.frames.Length - 1));
        }

        /// <summary>True when the clip has a sprite at that place.</summary>
        static bool Has(SpriteClip clip, int index) => clip != null && index >= 0 && index < clip.frames.Length;
    }
}
