using System;
using System.Collections.Generic;
using UnityEngine;

namespace MMZ5.EditorTools
{
    /// <summary>One animation as it is written in the content file.</summary>
    [Serializable]
    public sealed class ClipRecord
    {
        /// <summary>Name of the clip asset, such as SO_Anim_Zero_Run.</summary>
        public string name;

        /// <summary>Asset path of the sheet the sprites are cut from.</summary>
        public string sheet;

        /// <summary>Sprites in playing order, by name. One from another sheet is written as path#name; an empty text is an empty place.</summary>
        public string[] sprites = new string[0];

        /// <summary>Sprites shown per second.</summary>
        public float fps;

        /// <summary>Repeat when the last sprite has been shown.</summary>
        public bool loop;

        /// <summary>Sprite to return to when looping.</summary>
        public int loopStart;
    }

    /// <summary>One attack as it is written in the content file.</summary>
    [Serializable]
    public sealed class AttackRecord
    {
        /// <summary>Name of the attack asset, such as SO_AttackData_ZSaberSlash1.</summary>
        public string name;

        /// <summary>Name of the clip asset it plays; empty for none.</summary>
        public string clip;

        /// <summary>Hit points removed from each target.</summary>
        public int damage;

        /// <summary>Hit area relative to the feet, facing right.</summary>
        public Rect area;

        /// <summary>First animation frame that hurts.</summary>
        public int activeFrom;

        /// <summary>Last animation frame that hurts.</summary>
        public int activeTo;

        /// <summary>From this frame on, another press chains into the next swing.</summary>
        public int chainFrame;
    }

    /// <summary>Everything in the content file.</summary>
    [Serializable]
    public sealed class ContentRecords
    {
        /// <summary>Every animation, by name.</summary>
        public List<ClipRecord> clips = new List<ClipRecord>();

        /// <summary>Every attack, by name.</summary>
        public List<AttackRecord> attacks = new List<AttackRecord>();
    }
}
