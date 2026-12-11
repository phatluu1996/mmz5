using MMZ5.EditorTools;
using NUnit.Framework;
using UnityEngine;

namespace MMZ5.Tests
{
    /// <summary>The Animation Viewer's changes to a clip and its preview clock.</summary>
    public sealed class ClipEditingTests
    {
        /// <summary>Clip under test, with four different sprites.</summary>
        SpriteClip clip;

        /// <summary>The sprites the clip starts with, in order.</summary>
        Sprite[] sprites;

        /// <summary>Texture the sprites are cut from.</summary>
        Texture2D texture;

        [SetUp]
        public void SetUp()
        {
            texture = new Texture2D(4, 4);
            sprites = new Sprite[4];
            for (int i = 0; i < sprites.Length; i++) sprites[i] = Sprite.Create(texture, new Rect(0, 0, 4, 4), Vector2.zero);
            clip = ScriptableObject.CreateInstance<SpriteClip>();
            clip.frames = (Sprite[])sprites.Clone();
            clip.fps = 10f;
            clip.loop = true;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var sprite in sprites) Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(clip);
        }

        [Test]
        public void MovingASpriteKeepsTheOthersInOrder()
        {
            Assert.IsTrue(ClipFrames.Move(clip, 0, 2));
            CollectionAssert.AreEqual(new[] { sprites[1], sprites[2], sprites[0], sprites[3] }, clip.frames);
            Assert.IsFalse(ClipFrames.Move(clip, 1, 1));
            Assert.IsFalse(ClipFrames.Move(clip, 0, 9));
        }

        [Test]
        public void DuplicatingHoldsASpriteForTwiceAsLong()
        {
            ClipFrames.Duplicate(clip, 1);
            CollectionAssert.AreEqual(new[] { sprites[0], sprites[1], sprites[1], sprites[2], sprites[3] }, clip.frames);
            Assert.AreEqual(0.5f, clip.Length, 0.0001f);
        }

        [Test]
        public void InsertingAndReplacingPutTheSpriteWhereAsked()
        {
            ClipFrames.Insert(clip, 1, sprites[3]);
            Assert.AreSame(sprites[3], clip.frames[1]);
            Assert.AreEqual(5, clip.frames.Length);
            ClipFrames.Replace(clip, 0, sprites[2]);
            Assert.AreSame(sprites[2], clip.frames[0]);
        }

        [Test]
        public void RemovingKeepsTheLoopStartInsideTheClipAndTheLastSprite()
        {
            clip.loopStart = 3;
            Assert.IsTrue(ClipFrames.RemoveAt(clip, 3));
            Assert.AreEqual(2, clip.loopStart);
            ClipFrames.RemoveAt(clip, 0);
            ClipFrames.RemoveAt(clip, 0);
            Assert.IsFalse(ClipFrames.RemoveAt(clip, 0));
            Assert.AreEqual(1, clip.frames.Length);
        }

        [Test]
        public void ClampRefusesASpeedBelowTheLowest()
        {
            clip.fps = 0f;
            ClipFrames.Clamp(clip);
            Assert.AreEqual(ClipFrames.MinFps, clip.fps);
        }

        [Test]
        public void PreviewLoopsBackToTheLoopStart()
        {
            clip.loopStart = 2;
            var playback = new ClipPlayback();
            playback.Restart();
            playback.Advance(clip, 0.35f);
            Assert.AreEqual(3, playback.Frame(clip));
            playback.Advance(clip, 0.1f);
            Assert.AreEqual(2, playback.Frame(clip));
            Assert.IsTrue(playback.Playing);
        }

        [Test]
        public void PreviewOfAClipThatDoesNotLoopStopsOnTheLastSpriteAndStartsOver()
        {
            clip.loop = false;
            var playback = new ClipPlayback();
            playback.Restart();
            playback.Advance(clip, 1f);
            Assert.IsFalse(playback.Playing);
            Assert.AreEqual(3, playback.Frame(clip));
            playback.Toggle(clip);
            Assert.IsTrue(playback.Playing);
            Assert.AreEqual(0, playback.Frame(clip));
        }

        [Test]
        public void PreviewSpeedAndSeekingFollowTheClip()
        {
            var playback = new ClipPlayback { Speed = 0.5f };
            playback.Restart();
            playback.Advance(clip, 0.25f);
            Assert.AreEqual(1, playback.Frame(clip));
            playback.Seek(clip, 99);
            Assert.IsFalse(playback.Playing);
            Assert.AreEqual(3, playback.Frame(clip));
        }
    }
}
