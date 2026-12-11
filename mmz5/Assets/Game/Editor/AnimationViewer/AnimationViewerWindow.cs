using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MMZ5.EditorTools
{
    /// <summary>
    /// Editor window that plays and edits <see cref="SpriteClip"/> assets without entering Play mode,
    /// laid out like Unity's Animation window: clips on the left, the preview in the middle, the clip's
    /// values on the right and a timeline below (D-031). Changes go straight into the asset, with undo.
    /// </summary>
    public sealed class AnimationViewerWindow : EditorWindow
    {
        /// <summary>What a sprite chosen in the object picker is for.</summary>
        enum PickFor { Nothing, Adding, Replacing }

        /// <summary>Width of the clip list, in pixels.</summary>
        const float ListWidth = 200f;

        /// <summary>Width of the panel with the clip's values, in pixels.</summary>
        const float PropertiesWidth = 240f;

        /// <summary>Width of the labels in that panel, in pixels.</summary>
        const float PropertyLabelWidth = 80f;

        /// <summary>Height of the timeline, in pixels.</summary>
        const float TimelineHeight = 112f;

        /// <summary>Width one second takes on the timeline, in pixels.</summary>
        const float PixelsPerSecond = 560f;

        /// <summary>Narrowest a sprite may get on the timeline, in pixels, so it can still be grabbed.</summary>
        const float MinFrameWidth = 24f;

        /// <summary>Largest picture of a sprite on the timeline, in pixels.</summary>
        const float MaxThumb = 56f;

        /// <summary>Height of the timeline's ruler, in pixels.</summary>
        const float RulerHeight = 16f;

        /// <summary>Seconds between marks on the ruler.</summary>
        const float RulerStep = 0.1f;

        /// <summary>Height of the number under each sprite on the timeline, in pixels.</summary>
        const float LabelHeight = 14f;

        /// <summary>Height of the bar that marks the looping part, in pixels.</summary>
        const float LoopBarHeight = 3f;

        /// <summary>Room kept free around the sprite in the preview, as a share of its size.</summary>
        const float PreviewRoom = 1.4f;

        /// <summary>Gap under the ground line of the preview, as a share of its height.</summary>
        const float GroundShare = 0.12f;

        /// <summary>Start of every clip asset's name, left out of the list to keep it short.</summary>
        const string NamePrefix = "SO_Anim_";

        /// <summary>Identifies this window's object picker among the editor's.</summary>
        const int PickerControl = 0x4D5A3531;

        /// <summary>Preview speeds on offer; 1 is the speed of the game.</summary>
        static readonly float[] Speeds = { 0.1f, 0.25f, 0.5f, 1f };

        /// <summary>Those speeds as shown in the menu.</summary>
        static readonly string[] SpeedNames = { "0.1x", "0.25x", "0.5x", "1x" };

        /// <summary>Background of the preview.</summary>
        static readonly Color StageColor = new Color(0.13f, 0.13f, 0.13f);

        /// <summary>Ground line of the preview.</summary>
        static readonly Color GroundColor = new Color(0.35f, 0.56f, 0.54f);

        /// <summary>Background of a sprite on the timeline.</summary>
        static readonly Color FrameColor = new Color(0.15f, 0.15f, 0.15f);

        /// <summary>Background of the sprite being shown.</summary>
        static readonly Color PlayingColor = new Color(0.13f, 0.25f, 0.36f);

        /// <summary>Outline of the chosen sprite.</summary>
        static readonly Color SelectedColor = Color.white;

        /// <summary>Marks the looping part and the place a dragged sprite would land.</summary>
        static readonly Color LoopColor = new Color(1f, 0.85f, 0.3f);

        /// <summary>The clip on show. Serialized so it survives a script reload.</summary>
        [SerializeField] SpriteClip clip;

        /// <summary>Text the clip list is narrowed by.</summary>
        [SerializeField] string filter = "";

        /// <summary>Index of the chosen preview speed.</summary>
        [SerializeField] int speed = Speeds.Length - 1;

        /// <summary>Every clip in the project, by name.</summary>
        readonly List<SpriteClip> clips = new List<SpriteClip>();

        /// <summary>Where the preview is in the clip.</summary>
        readonly ClipPlayback playback = new ClipPlayback();

        /// <summary>Scroll position of the clip list.</summary>
        Vector2 listScroll;

        /// <summary>Scroll position of the timeline.</summary>
        Vector2 trackScroll;

        /// <summary>Index of the chosen sprite, which the buttons act on.</summary>
        int selected;

        /// <summary>Editor time of the last preview update, in seconds.</summary>
        double lastUpdate;

        /// <summary>Index of the sprite picked up on the timeline, or -1.</summary>
        int dragFrom = -1;

        /// <summary>True once that sprite has been moved off its place.</summary>
        bool dragging;

        /// <summary>What the open object picker is for.</summary>
        PickFor picking;

        /// <summary>List row style, made on first use.</summary>
        GUIStyle rowStyle;

        /// <summary>Opens the window.</summary>
        [MenuItem("MMZ5/Animation Viewer")]
        public static void Open() => GetWindow<AnimationViewerWindow>("Animation Viewer");

        /// <summary>Starts following the editor.</summary>
        void OnEnable()
        {
            FindClips();
            lastUpdate = EditorApplication.timeSinceStartup;
            EditorApplication.update += Advance;
            EditorApplication.projectChanged += FindClips;
            Undo.undoRedoPerformed += Repaint;
            wantsMouseMove = false;
        }

        /// <summary>Stops following the editor.</summary>
        void OnDisable()
        {
            EditorApplication.update -= Advance;
            EditorApplication.projectChanged -= FindClips;
            Undo.undoRedoPerformed -= Repaint;
        }

        /// <summary>Lists every clip in the project.</summary>
        void FindClips()
        {
            clips.Clear();
            foreach (var guid in AssetDatabase.FindAssets("t:" + nameof(SpriteClip)))
            {
                var found = AssetDatabase.LoadAssetAtPath<SpriteClip>(AssetDatabase.GUIDToAssetPath(guid));
                if (found != null) clips.Add(found);
            }
            clips.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            if (clip == null && clips.Count > 0) Show(clips[0]);
            Repaint();
        }

        /// <summary>Moves the preview on with the editor's clock.</summary>
        void Advance()
        {
            double now = EditorApplication.timeSinceStartup;
            float dt = (float)(now - lastUpdate);
            lastUpdate = now;
            if (clip == null || !playback.Playing) return;
            int before = playback.Frame(clip);
            playback.Speed = Speeds[speed];
            playback.Advance(clip, dt);
            if (before != playback.Frame(clip) || !playback.Playing) Repaint();
        }

        /// <summary>Puts a clip on show, playing from its start.</summary>
        void Show(SpriteClip next)
        {
            clip = next;
            selected = 0;
            dragFrom = -1;
            playback.Restart();
            Repaint();
        }

        /// <summary>Draws the window.</summary>
        void OnGUI()
        {
            TakePickedSprite();
            TakeKeys();
            using (new EditorGUILayout.HorizontalScope(GUILayout.ExpandHeight(true)))
            {
                DrawList();
                DrawStage();
                DrawProperties();
            }
            if (clip == null) return;
            DrawFrameButtons();
            DrawTimeline();
        }

        /// <summary>Draws the searchable list of clips.</summary>
        void DrawList()
        {
            rowStyle ??= new GUIStyle(EditorStyles.toolbarButton) { alignment = TextAnchor.MiddleLeft };
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(ListWidth)))
            {
                using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
                    filter = EditorGUILayout.TextField(filter, EditorStyles.toolbarSearchField);
                listScroll = EditorGUILayout.BeginScrollView(listScroll);
                foreach (var entry in clips)
                {
                    if (entry == null || entry.name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    bool shown = entry == clip;
                    string label = entry.name.StartsWith(NamePrefix, StringComparison.Ordinal) ? entry.name.Substring(NamePrefix.Length) : entry.name;
                    if (GUILayout.Toggle(shown, label, rowStyle) && !shown) Show(entry);
                }
                EditorGUILayout.EndScrollView();
            }
        }

        /// <summary>Draws the playing controls and the preview.</summary>
        void DrawStage()
        {
            using (new EditorGUILayout.VerticalScope())
            {
                using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
                {
                    using (new EditorGUI.DisabledScope(clip == null))
                    {
                        if (GUILayout.Button(new GUIContent("|<", "First sprite"), EditorStyles.toolbarButton)) Seek(0);
                        if (GUILayout.Button(new GUIContent("<", "Previous sprite (Left)"), EditorStyles.toolbarButton)) Seek(Frame - 1);
                        if (GUILayout.Button(new GUIContent(playback.Playing ? "Pause" : "Play", "Space"), EditorStyles.toolbarButton)) playback.Toggle(clip);
                        if (GUILayout.Button(new GUIContent(">", "Next sprite (Right)"), EditorStyles.toolbarButton)) Seek(Frame + 1);
                        if (GUILayout.Button(new GUIContent(">|", "Last sprite"), EditorStyles.toolbarButton)) Seek(int.MaxValue);
                        speed = EditorGUILayout.Popup(speed, SpeedNames, EditorStyles.toolbarPopup, GUILayout.Width(60f));
                    }
                    GUILayout.FlexibleSpace();
                    if (clip != null && clip.frames.Length > 0)
                    {
                        var sprite = clip.frames[Frame];
                        GUILayout.Label($"Frame {Frame} / {clip.frames.Length - 1}   {(sprite != null ? sprite.name : "(none)")}", EditorStyles.miniLabel);
                    }
                }
                var stage = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                if (Event.current.type == EventType.Repaint) DrawPreview(stage);
            }
        }

        /// <summary>Draws the sprite on show, standing on a ground line, as large as whole pixels allow.</summary>
        void DrawPreview(Rect stage)
        {
            EditorGUI.DrawRect(stage, StageColor);
            if (clip == null || clip.frames.Length == 0) return;
            float widest = 1f, tallest = 1f;
            foreach (var each in clip.frames)
            {
                if (each == null) continue;
                widest = Mathf.Max(widest, each.rect.width);
                tallest = Mathf.Max(tallest, each.rect.height);
            }
            // The same zoom for every sprite of the clip, so the picture does not jump in size.
            float zoom = Mathf.Max(1f, Mathf.Floor(Mathf.Min(stage.width / (widest * PreviewRoom), stage.height / (tallest * PreviewRoom))));
            float ground = Mathf.Round(stage.yMax - stage.height * GroundShare);
            EditorGUI.DrawRect(new Rect(stage.x, ground, stage.width, 1f), GroundColor);
            var sprite = clip.frames[Frame];
            if (sprite == null) return;
            var size = sprite.rect.size * zoom;
            var place = new Rect(
                Mathf.Round(stage.center.x - sprite.pivot.x * zoom),
                ground - (sprite.rect.height - sprite.pivot.y) * zoom,
                size.x, size.y);
            GUI.BeginClip(stage);
            place.position -= stage.position;
            DrawSprite(place, sprite);
            GUI.EndClip();
        }

        /// <summary>Draws the clip's values and writes changes into the asset.</summary>
        void DrawProperties()
        {
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(PropertiesWidth)))
            {
                float labels = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = PropertyLabelWidth;
                var chosen = (SpriteClip)EditorGUILayout.ObjectField("Clip", clip, typeof(SpriteClip), false);
                if (chosen != clip) Show(chosen);
                if (clip != null)
                {
                    EditorGUI.BeginChangeCheck();
                    float fps = EditorGUILayout.FloatField(new GUIContent("FPS", "Sprites shown per second."), clip.fps);
                    bool loop = EditorGUILayout.Toggle(new GUIContent("Loop", "Repeat when the last sprite has been shown."), clip.loop);
                    int loopStart = clip.loopStart;
                    using (new EditorGUI.DisabledScope(!loop))
                        loopStart = EditorGUILayout.IntField(new GUIContent("Loop Start", "Sprite to return to when looping; earlier ones play once."), loopStart);
                    if (EditorGUI.EndChangeCheck())
                        Edit("Change Clip Timing", () => { clip.fps = fps; clip.loop = loop; clip.loopStart = loopStart; });
                    EditorGUILayout.LabelField("Length", $"{clip.Length:0.000} s, {clip.frames.Length} sprites");
                    using (new EditorGUI.DisabledScope(!EditorUtility.IsDirty(clip)))
                        if (GUILayout.Button(new GUIContent("Save", "Write the changes to the asset file now."))) AssetDatabase.SaveAssetIfDirty(clip);
                }
                EditorGUIUtility.labelWidth = labels;
            }
        }

        /// <summary>Draws the buttons that act on the chosen sprite.</summary>
        void DrawFrameButtons()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                int count = clip.frames.Length;
                if (GUILayout.Button(new GUIContent("Add Sprite", "Put a sprite after the chosen one. Sprites can also be dragged in from the Project window."), EditorStyles.toolbarButton)) Pick(PickFor.Adding);
                using (new EditorGUI.DisabledScope(count == 0))
                {
                    if (GUILayout.Button("Replace", EditorStyles.toolbarButton)) Pick(PickFor.Replacing);
                    if (GUILayout.Button(new GUIContent("Duplicate", "Show the chosen sprite twice, which holds it longer."), EditorStyles.toolbarButton))
                        Edit("Duplicate Sprite", () => { ClipFrames.Duplicate(clip, selected); selected++; });
                }
                using (new EditorGUI.DisabledScope(count <= 1))
                    if (GUILayout.Button(new GUIContent("Delete", "Delete key"), EditorStyles.toolbarButton)) Edit("Delete Sprite", () => ClipFrames.RemoveAt(clip, selected));
                using (new EditorGUI.DisabledScope(selected <= 0))
                    if (GUILayout.Button("< Move", EditorStyles.toolbarButton)) MoveSelected(selected - 1);
                using (new EditorGUI.DisabledScope(selected >= count - 1))
                    if (GUILayout.Button("Move >", EditorStyles.toolbarButton)) MoveSelected(selected + 1);
                GUILayout.FlexibleSpace();
            }
        }

        /// <summary>Draws the timeline: every sprite as wide as it lasts, under a ruler in seconds.</summary>
        void DrawTimeline()
        {
            var view = GUILayoutUtility.GetRect(0f, TimelineHeight, GUILayout.ExpandWidth(true));
            int count = clip.frames.Length;
            float width = Mathf.Max(MinFrameWidth, PixelsPerSecond / clip.fps);
            float thumb = Mathf.Min(width - 2f, MaxThumb);
            var content = new Rect(0f, 0f, Mathf.Max(view.width, count * width), view.height - GUI.skin.horizontalScrollbar.fixedHeight);
            trackScroll = GUI.BeginScrollView(view, trackScroll, content, true, false);
            var current = Event.current;
            if (current.type == EventType.Repaint)
            {
                for (float time = 0f; time < clip.Length + RulerStep * 0.5f; time += RulerStep)
                    GUI.Label(new Rect(time * clip.fps * width, 0f, width * clip.fps * RulerStep, RulerHeight), $"{time:0.0}s", EditorStyles.miniLabel);
            }
            int hover = -1;
            for (int i = 0; i < count; i++)
            {
                var cell = new Rect(i * width, RulerHeight, width - 1f, thumb + LabelHeight + LoopBarHeight);
                if (cell.Contains(current.mousePosition)) hover = i;
                if (current.type != EventType.Repaint) continue;
                EditorGUI.DrawRect(cell, i == Frame ? PlayingColor : FrameColor);
                if (clip.loop && i >= clip.loopStart) EditorGUI.DrawRect(new Rect(cell.x, cell.y, cell.width, LoopBarHeight), LoopColor);
                if (clip.frames[i] != null) DrawSprite(Fit(clip.frames[i], new Rect(cell.center.x - thumb * 0.5f, cell.y + LoopBarHeight, thumb, thumb)), clip.frames[i]);
                GUI.Label(new Rect(cell.x, cell.yMax - LabelHeight, cell.width, LabelHeight), i.ToString(), EditorStyles.centeredGreyMiniLabel);
                if (i == selected) Outline(cell, SelectedColor);
                if (dragging && i == hover && i != dragFrom) Outline(cell, LoopColor);
            }
            TakeTimelineMouse(current, hover);
            TakeDroppedSprites(current, content);
            GUI.EndScrollView();
        }

        /// <summary>Chooses a sprite on a click and moves it on a drag.</summary>
        /// <param name="hover">Index of the sprite under the pointer, or -1.</param>
        void TakeTimelineMouse(Event current, int hover)
        {
            switch (current.type)
            {
                case EventType.MouseDown when current.button == 0 && hover >= 0:
                    Seek(hover);
                    dragFrom = hover;
                    dragging = false;
                    current.Use();
                    break;
                case EventType.MouseDrag when dragFrom >= 0:
                    dragging = true;
                    Repaint();
                    current.Use();
                    break;
                case EventType.MouseUp when dragFrom >= 0:
                    if (dragging && hover >= 0) MoveSelected(hover);
                    dragFrom = -1;
                    dragging = false;
                    current.Use();
                    Repaint();
                    break;
            }
        }

        /// <summary>Adds sprites dragged in from the Project window after the chosen one.</summary>
        void TakeDroppedSprites(Event current, Rect area)
        {
            if (current.type != EventType.DragUpdated && current.type != EventType.DragPerform) return;
            if (!area.Contains(current.mousePosition)) return;
            var dropped = DragAndDrop.objectReferences.OfType<Sprite>().ToArray();
            if (dropped.Length == 0) return;
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            if (current.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                Edit("Add Sprites", () =>
                {
                    foreach (var sprite in dropped) AddAfterSelected(sprite);
                });
            }
            current.Use();
        }

        /// <summary>Opens the object picker for a sprite.</summary>
        void Pick(PickFor purpose)
        {
            picking = purpose;
            EditorGUIUtility.ShowObjectPicker<Sprite>(null, false, "", PickerControl);
        }

        /// <summary>Uses the sprite chosen in the object picker once it closes.</summary>
        void TakePickedSprite()
        {
            var current = Event.current;
            if (picking == PickFor.Nothing || current.type != EventType.ExecuteCommand || current.commandName != "ObjectSelectorClosed") return;
            if (EditorGUIUtility.GetObjectPickerControlID() != PickerControl) return;
            var sprite = EditorGUIUtility.GetObjectPickerObject() as Sprite;
            var purpose = picking;
            picking = PickFor.Nothing;
            if (sprite == null || clip == null) return;
            if (purpose == PickFor.Adding) Edit("Add Sprite", () => AddAfterSelected(sprite));
            else Edit("Replace Sprite", () => ClipFrames.Replace(clip, selected, sprite));
        }

        /// <summary>Handles the keys: Space plays, the arrows step, Delete removes.</summary>
        void TakeKeys()
        {
            var current = Event.current;
            if (clip == null || current.type != EventType.KeyDown || EditorGUIUtility.editingTextField) return;
            switch (current.keyCode)
            {
                case KeyCode.Space: playback.Toggle(clip); break;
                case KeyCode.LeftArrow: Seek(Frame - 1); break;
                case KeyCode.RightArrow: Seek(Frame + 1); break;
                case KeyCode.Delete: Edit("Delete Sprite", () => ClipFrames.RemoveAt(clip, selected)); break;
                default: return;
            }
            current.Use();
            Repaint();
        }

        /// <summary>Index of the sprite on show.</summary>
        int Frame => playback.Frame(clip);

        /// <summary>Stops on a sprite and chooses it.</summary>
        void Seek(int frame)
        {
            if (clip == null || clip.frames.Length == 0) return;
            selected = Mathf.Clamp(frame, 0, clip.frames.Length - 1);
            playback.Seek(clip, selected);
            Repaint();
        }

        /// <summary>Moves the chosen sprite to another place and keeps it chosen.</summary>
        void MoveSelected(int to)
        {
            int from = selected;
            Edit("Move Sprite", () => { if (ClipFrames.Move(clip, from, to)) selected = to; });
        }

        /// <summary>Puts a sprite after the chosen one and chooses it.</summary>
        void AddAfterSelected(Sprite sprite)
        {
            int at = clip.frames.Length == 0 ? 0 : selected + 1;
            ClipFrames.Insert(clip, at, sprite);
            selected = at;
        }

        /// <summary>Changes the clip so that it can be undone and gets saved.</summary>
        /// <param name="label">Name of the step in the Undo menu.</param>
        void Edit(string label, Action change)
        {
            Undo.RecordObject(clip, label);
            change();
            ClipFrames.Clamp(clip);
            EditorUtility.SetDirty(clip);
            selected = Mathf.Clamp(selected, 0, Mathf.Max(0, clip.frames.Length - 1));
            Repaint();
        }

        /// <summary>Draws a sprite from its sheet into a rectangle.</summary>
        static void DrawSprite(Rect place, Sprite sprite)
        {
            var texture = sprite.texture;
            var cut = sprite.rect;
            var coords = new Rect(cut.x / texture.width, cut.y / texture.height, cut.width / texture.width, cut.height / texture.height);
            GUI.DrawTextureWithTexCoords(place, texture, coords);
        }

        /// <summary>Finds the largest rectangle of the sprite's shape that fits inside a box, centred.</summary>
        static Rect Fit(Sprite sprite, Rect box)
        {
            var size = sprite.rect.size;
            float scale = Mathf.Min(box.width / size.x, box.height / size.y);
            size *= scale;
            return new Rect(box.center.x - size.x * 0.5f, box.center.y - size.y * 0.5f, size.x, size.y);
        }

        /// <summary>Draws a one-pixel frame around a rectangle.</summary>
        static void Outline(Rect area, Color color)
        {
            EditorGUI.DrawRect(new Rect(area.x, area.y, area.width, 1f), color);
            EditorGUI.DrawRect(new Rect(area.x, area.yMax - 1f, area.width, 1f), color);
            EditorGUI.DrawRect(new Rect(area.x, area.y, 1f, area.height), color);
            EditorGUI.DrawRect(new Rect(area.xMax - 1f, area.y, 1f, area.height), color);
        }
    }
}
