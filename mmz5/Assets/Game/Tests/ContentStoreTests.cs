using System.Collections.Generic;
using MMZ5.EditorTools;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MMZ5.Tests
{
    /// <summary>The content file: writing clips and attacks down and reading them back.</summary>
    public sealed class ContentStoreTests
    {
        /// <summary>A clip of the project to read sprites from.</summary>
        const string RunClip = ContentStore.ClipFolder + "/SO_Anim_Zero_Run.asset";

        /// <summary>Objects made by a test, destroyed after it.</summary>
        readonly List<Object> made = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var each in made) Object.DestroyImmediate(each);
            made.Clear();
        }

        /// <summary>Makes an object that is destroyed after the test.</summary>
        T Make<T>() where T : ScriptableObject
        {
            var asset = ScriptableObject.CreateInstance<T>();
            made.Add(asset);
            return asset;
        }

        [Test]
        public void ClipWrittenDownAndReadBackIsTheSame()
        {
            var source = AssetDatabase.LoadAssetAtPath<SpriteClip>(RunClip);
            Assert.IsNotNull(source, "the run clip of the project");
            var records = new ContentRecords();
            records.clips.Add(ContentStore.Capture(source));
            var read = ContentStore.FromJson(ContentStore.ToJson(records)).clips[0];
            var copy = Make<SpriteClip>();
            Assert.IsTrue(ContentStore.Apply(read, copy));
            CollectionAssert.AreEqual(source.frames, copy.frames);
            Assert.AreEqual(source.fps, copy.fps);
            Assert.AreEqual(source.loop, copy.loop);
            Assert.AreEqual(source.loopStart, copy.loopStart);
        }

        [Test]
        public void ClipKeepsAnEmptyPlaceAndASpriteFromAnotherSheet()
        {
            var source = AssetDatabase.LoadAssetAtPath<SpriteClip>(RunClip);
            var other = AssetDatabase.LoadAssetAtPath<SpriteClip>(ContentStore.ClipFolder + "/SO_Anim_Zero_BusterStand.asset");
            Assert.IsNotNull(other, "the standing shot clip of the project");
            var mixed = Make<SpriteClip>();
            mixed.frames = new[] { source.frames[0], null, other.frames[0] };
            var copy = Make<SpriteClip>();
            Assert.IsTrue(ContentStore.Apply(ContentStore.Capture(mixed), copy));
            CollectionAssert.AreEqual(mixed.frames, copy.frames);
        }

        [Test]
        public void ClipIsLeftAloneWhenASpriteIsUnknown()
        {
            var source = AssetDatabase.LoadAssetAtPath<SpriteClip>(RunClip);
            var record = ContentStore.Capture(source);
            record.sprites[1] = "NoSuchSprite";
            var copy = Make<SpriteClip>();
            copy.fps = 7f;
            var missing = new List<string>();
            Assert.IsFalse(ContentStore.Apply(record, copy, missing));
            Assert.AreEqual(0, copy.frames.Length);
            Assert.AreEqual(7f, copy.fps);
            Assert.AreEqual(1, missing.Count);
            StringAssert.Contains("NoSuchSprite", missing[0]);
        }

        [Test]
        public void AttackWrittenDownAndReadBackIsTheSame()
        {
            var move = Make<AttackMove>();
            move.clip = AssetDatabase.LoadAssetAtPath<SpriteClip>(RunClip);
            move.damage = 5;
            move.area = new Rect(0.5f, 1f, 2f, 3f);
            move.activeFrames = new Vector2Int(2, 4);
            move.chainFrame = 6;
            var records = new ContentRecords();
            records.attacks.Add(ContentStore.Capture(move));
            var copy = Make<AttackMove>();
            ContentStore.Apply(ContentStore.FromJson(ContentStore.ToJson(records)).attacks[0], copy);
            Assert.AreSame(move.clip, copy.clip);
            Assert.AreEqual(5, copy.damage);
            Assert.AreEqual(move.area, copy.area);
            Assert.AreEqual(move.activeFrames, copy.activeFrames);
            Assert.AreEqual(6, copy.chainFrame);
        }

        [Test]
        public void RecordsAreWrittenInNameOrder()
        {
            var records = new ContentRecords();
            records.clips.Add(new ClipRecord { name = "B" });
            records.clips.Add(new ClipRecord { name = "A" });
            var read = ContentStore.FromJson(ContentStore.ToJson(records));
            Assert.AreEqual("A", read.clips[0].name);
            Assert.AreEqual("B", read.clips[1].name);
        }
    }
}
