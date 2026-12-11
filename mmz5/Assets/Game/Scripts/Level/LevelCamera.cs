using UnityEngine;

namespace MMZ5
{
    /// <summary>Follows a target inside a fixed area.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class LevelCamera : MonoBehaviour
    {
        [Tooltip("What to follow.")]
        public Transform target;

        [Tooltip("Area the view may never leave, in world units.")]
        public Rect bounds = new Rect(-20f, -5f, 60f, 24f);

        [Tooltip("Where the view centre sits relative to the target.")]
        [SerializeField] Vector2 offset = new Vector2(0f, 1.5f);

        [Tooltip("Roughly how long the view takes to catch up, in seconds.")]
        [SerializeField] float smoothTime = 0.1f;

        /// <summary>The camera being moved.</summary>
        Camera cam;

        /// <summary>Smoothing speed, kept between frames.</summary>
        Vector2 velocity;

        void Awake() => cam = GetComponent<Camera>();

        void LateUpdate()
        {
            if (target == null) return;
            var half = new Vector2(cam.orthographicSize * cam.aspect, cam.orthographicSize);
            var goal = (Vector2)target.position + offset;
            goal.x = Clamp(goal.x, bounds.xMin + half.x, bounds.xMax - half.x);
            goal.y = Clamp(goal.y, bounds.yMin + half.y, bounds.yMax - half.y);
            var next = Vector2.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
            transform.position = new Vector3(next.x, next.y, transform.position.z);
        }

        /// <summary>Clamps a value; an area smaller than the view is simply centred.</summary>
        static float Clamp(float value, float min, float max) =>
            min > max ? (min + max) * 0.5f : Mathf.Clamp(value, min, max);
    }
}
