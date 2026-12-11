using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MMZ5.EditorTools
{
    /// <summary>
    /// Keeps the animations and attacks in a JSON file beside the assets (D-032). The assets are what the game
    /// uses; the file is what <see cref="ContentBuilder"/> rebuilds them from, so edits made by hand survive a rebuild.
    /// </summary>
    public static class ContentStore
    {
        /// <summary>Asset path of the content file.</summary>
        public const string FilePath = "Assets/Game/Content/content.json";

        /// <summary>Folder of the clip assets.</summary>
        public const string ClipFolder = "Assets/Game/Content/Animations";

        /// <summary>Folder of the attack assets.</summary>
        public const string AttackFolder = "Assets/Game/Content/AttackData";

        /// <summary>Separates the sheet from the name of a sprite that is not on the clip's own sheet.</summary>
        const char OtherSheet = '#';

        /// <summary>Writes a clip down.</summary>
        public static ClipRecord Capture(SpriteClip clip)
        {
            var first = clip.frames.FirstOrDefault(sprite => sprite != null);
            string sheet = first != null ? AssetDatabase.GetAssetPath(first) : "";
            return new ClipRecord
            {
                name = clip.name,
                sheet = sheet,
                sprites = clip.frames.Select(sprite => Name(sprite, sheet)).ToArray(),
                fps = clip.fps,
                loop = clip.loop,
                loopStart = clip.loopStart,
            };
        }

        /// <summary>Writes an attack down.</summary>
        public static AttackRecord Capture(AttackMove move) => new AttackRecord
        {
            name = move.name,
            clip = move.clip != null ? move.clip.name : "",
            damage = move.damage,
            area = move.area,
            activeFrom = move.activeFrames.x,
            activeTo = move.activeFrames.y,
            chainFrame = move.chainFrame,
        };

        /// <summary>Makes a clip what its record says. The clip is left alone when a sprite cannot be found.</summary>
        /// <param name="missing">Receives the sprites that were not found.</param>
        /// <returns>True when the clip was filled.</returns>
        public static bool Apply(ClipRecord record, SpriteClip clip, List<string> missing = null)
        {
            var sheets = new Dictionary<string, Dictionary<string, Sprite>>();
            var frames = new Sprite[record.sprites.Length];
            bool complete = true;
            for (int i = 0; i < frames.Length; i++)
            {
                string entry = record.sprites[i];
                if (string.IsNullOrEmpty(entry)) continue;
                int cut = entry.IndexOf(OtherSheet);
                string sheet = cut < 0 ? record.sheet : entry.Substring(0, cut);
                string sprite = cut < 0 ? entry : entry.Substring(cut + 1);
                if (!sheets.TryGetValue(sheet, out var sprites))
                    sheets[sheet] = sprites = AssetDatabase.LoadAllAssetsAtPath(sheet).OfType<Sprite>().ToDictionary(each => each.name);
                if (sprites.TryGetValue(sprite, out frames[i])) continue;
                complete = false;
                missing?.Add(sheet + OtherSheet + sprite);
            }
            if (!complete) return false;
            clip.frames = frames;
            clip.fps = record.fps;
            clip.loop = record.loop;
            clip.loopStart = record.loopStart;
            ClipFrames.Clamp(clip);
            return true;
        }

        /// <summary>Makes an attack what its record says.</summary>
        public static void Apply(AttackRecord record, AttackMove move)
        {
            move.clip = string.IsNullOrEmpty(record.clip) ? null : AssetDatabase.LoadAssetAtPath<SpriteClip>(PathOf(ClipFolder, record.clip));
            move.damage = record.damage;
            move.area = record.area;
            move.activeFrames = new Vector2Int(record.activeFrom, record.activeTo);
            move.chainFrame = record.chainFrame;
        }

        /// <summary>Turns records into the text of the content file, in name order so changes read well in Git.</summary>
        public static string ToJson(ContentRecords records)
        {
            records.clips.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            records.attacks.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return JsonUtility.ToJson(records, true) + "\n";
        }

        /// <summary>Reads records from the text of a content file.</summary>
        public static ContentRecords FromJson(string json) => JsonUtility.FromJson<ContentRecords>(json) ?? new ContentRecords();

        /// <summary>Reads the content file; empty when there is none yet.</summary>
        public static ContentRecords Load() => File.Exists(FilePath) ? FromJson(File.ReadAllText(FilePath)) : new ContentRecords();

        /// <summary>Writes the content file, when it would change.</summary>
        public static void Save(ContentRecords records)
        {
            string json = ToJson(records);
            if (File.Exists(FilePath) && File.ReadAllText(FilePath) == json) return;
            File.WriteAllText(FilePath, json);
            AssetDatabase.ImportAsset(FilePath);
        }

        /// <summary>Writes every clip and attack asset into the content file, as they are now.</summary>
        [MenuItem("MMZ5/Content Data/Export Assets to JSON")]
        public static void ExportAll()
        {
            var records = new ContentRecords();
            records.clips.AddRange(All<SpriteClip>(ClipFolder).Select(Capture));
            records.attacks.AddRange(All<AttackMove>(AttackFolder).Select(Capture));
            Save(records);
        }

        /// <summary>Writes the assets with changes that are not saved yet into the content file, so a rebuild does not lose them.</summary>
        public static void ExportUnsaved()
        {
            if (!File.Exists(FilePath))
            {
                ExportAll();
                return;
            }
            var records = Load();
            bool changed = false;
            foreach (var clip in All<SpriteClip>(ClipFolder).Where(EditorUtility.IsDirty))
            {
                records.clips.RemoveAll(record => record.name == clip.name);
                records.clips.Add(Capture(clip));
                changed = true;
            }
            foreach (var move in All<AttackMove>(AttackFolder).Where(EditorUtility.IsDirty))
            {
                records.attacks.RemoveAll(record => record.name == move.name);
                records.attacks.Add(Capture(move));
                changed = true;
            }
            if (changed) Save(records);
        }

        /// <summary>Makes every clip and attack asset what the content file says. Assets the file does not name are left alone.</summary>
        [MenuItem("MMZ5/Content Data/Apply JSON to Assets")]
        public static void ApplyAll()
        {
            var records = Load();
            var missing = new List<string>();
            foreach (var record in records.clips)
            {
                var clip = AssetDatabase.LoadAssetAtPath<SpriteClip>(PathOf(ClipFolder, record.name));
                if (clip == null) continue;
                missing.Clear();
                if (Apply(record, clip, missing)) EditorUtility.SetDirty(clip);
                else Debug.LogError($"MMZ5: {FilePath} names sprites that do not exist for {record.name}: {string.Join(", ", missing)}. The clip was left as it is.");
            }
            foreach (var record in records.attacks)
            {
                var move = AssetDatabase.LoadAssetAtPath<AttackMove>(PathOf(AttackFolder, record.name));
                if (move == null) continue;
                Apply(record, move);
                EditorUtility.SetDirty(move);
            }
        }

        /// <summary>True for the asset paths the content file covers.</summary>
        public static bool Covers(string path) =>
            path.StartsWith(ClipFolder + "/", StringComparison.Ordinal) || path.StartsWith(AttackFolder + "/", StringComparison.Ordinal);

        /// <summary>Name a sprite is written by: its own, or path#name when it is on another sheet.</summary>
        static string Name(Sprite sprite, string sheet)
        {
            if (sprite == null) return "";
            string path = AssetDatabase.GetAssetPath(sprite);
            return path == sheet ? sprite.name : path + OtherSheet + sprite.name;
        }

        /// <summary>Asset path of a named asset in a folder.</summary>
        static string PathOf(string folder, string name) => folder + "/" + name + ".asset";

        /// <summary>Every asset of a kind in a folder.</summary>
        static IEnumerable<T> All<T>(string folder) where T : UnityEngine.Object
        {
            if (!AssetDatabase.IsValidFolder(folder)) yield break;
            foreach (var guid in AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { folder }))
            {
                var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
                if (asset != null) yield return asset;
            }
        }
    }
}
