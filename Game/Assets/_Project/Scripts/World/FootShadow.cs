using UnityEngine;

namespace ThreadsOfVengeance.World
{
    // Keeps a character's shadow on the ground below, fainter the higher they are.
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class FootShadow : MonoBehaviour
    {
        [SerializeField] private LayerMask ground;
        [SerializeField, Min(0.1f)] private float fadeHeight = 2.5f;

        private SpriteRenderer shade;
        private Color color;

        private void Awake()
        {
            shade = GetComponent<SpriteRenderer>();
            color = shade.color;
        }

        private void LateUpdate()
        {
            Vector2 feet = transform.parent.position;
            RaycastHit2D floor = Physics2D.Raycast(feet + Vector2.up * 0.1f, Vector2.down, fadeHeight, ground);
            shade.enabled = floor.collider != null;
            if (!shade.enabled) return;
            transform.position = floor.point;
            shade.color = new Color(color.r, color.g, color.b, color.a * (1f - floor.distance / fadeHeight));
        }
    }
}
