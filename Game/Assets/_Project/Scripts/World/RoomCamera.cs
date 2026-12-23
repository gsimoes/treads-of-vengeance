using UnityEngine;

namespace ThreadsOfVengeance.World
{
    // Follows Ren and stops at the edges of the room.
    [RequireComponent(typeof(Camera))]
    public sealed class RoomCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Rect room = new Rect(-9f, -1f, 18f, 8f);
        [SerializeField, Tooltip("Where Ren sits in the view, from its middle.")] private Vector2 offset = new Vector2(0f, 1.5f);
        [SerializeField, Min(0)] private float smoothTime = 0.15f;

        private Camera view;
        private Vector3 speed;

        private void Awake() => view = GetComponent<Camera>();

        private void Start() => transform.position = Goal();

        private void LateUpdate() =>
            transform.position = Vector3.SmoothDamp(transform.position, Goal(), ref speed, smoothTime);

        private Vector3 Goal()
        {
            float high = view.orthographicSize, wide = high * view.aspect;
            return new Vector3(
                Within(target.position.x + offset.x, room.xMin + wide, room.xMax - wide),
                Within(target.position.y + offset.y, room.yMin + high, room.yMax - high),
                transform.position.z);
        }

        // A room smaller than the view is centered in it.
        private static float Within(float value, float low, float high) =>
            low > high ? (low + high) / 2f : Mathf.Clamp(value, low, high);
    }
}
