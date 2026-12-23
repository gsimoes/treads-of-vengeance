using UnityEngine;

namespace ThreadsOfVengeance.Core
{
    // Gravity, ground and sideways speed for a character. Others say where to go; this moves the body.
    // It runs after them, so a jump asked for in a physics step happens in that step.
    [DefaultExecutionOrder(50)]
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public sealed class CharacterMotor : MonoBehaviour
    {
        [SerializeField] private LayerMask ground;
        [SerializeField, Min(0), Tooltip("How fast a push wears off, in units per second squared.")]
        private float pushFriction = 12f;

        private const float Skin = 0.015f;

        private readonly RaycastHit2D[] below = new RaycastHit2D[1];
        private Rigidbody2D body;
        private Collider2D shape;
        private ContactFilter2D floor;
        private float push, pace;

        public float Gravity { get; set; } = 19.6f;
        public float MaxFall { get; set; } = 12f;
        // The sideways speed asked for, and how quickly the body gets to it and stops from it.
        public float Drive { get; set; }
        public float Acceleration { get; set; } = 40f;
        public float Braking { get; set; } = 40f;
        public bool Grounded { get; private set; }
        public float Rising => body.linearVelocity.y;
        // Where physics has the feet. The transform is smoothed between steps, so it lags behind.
        public Vector2 Feet => body.position;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            shape = GetComponent<Collider2D>();
            body.gravityScale = 0f;
            floor.SetLayerMask(ground);
            floor.SetNormalAngle(45f, 135f);
        }

        // Half a step of gravity is added back so the arc peaks at the height asked for at any step length.
        public void Launch(float speed)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, speed + Gravity * Time.fixedDeltaTime / 2f);
            Grounded = false;
        }

        // For moves that decide their own fall, such as a dive or the pause of a hit in the air.
        public void SetRise(float speed) => body.linearVelocity = new Vector2(body.linearVelocity.x, speed);

        public void CutRise(float share)
        {
            if (Rising > 0f) body.linearVelocity = new Vector2(body.linearVelocity.x, Rising * share);
        }

        public void Push(float speed) => push = speed;

        public void PlaceAt(Vector2 feet)
        {
            body.position = feet;
            transform.position = new Vector3(feet.x, feet.y, transform.position.z);
            body.linearVelocity = Vector2.zero;
            Drive = push = pace = 0f;
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            float fall = Mathf.Max(body.linearVelocity.y - Gravity * dt, -MaxFall);
            // Looks as far as this step will fall, so a landing counts in the step it happens and not one later.
            Grounded = fall <= 0f && shape.Cast(Vector2.down, floor, below, Skin - fall * dt) > 0;
            bool slowing = Mathf.Abs(Drive) < Mathf.Abs(pace) && Drive * pace >= 0f;
            pace = Mathf.MoveTowards(pace, Drive, (slowing ? Braking : Acceleration) * dt);
            body.linearVelocity = new Vector2(pace + push, fall);
            push = Mathf.MoveTowards(push, 0f, pushFriction * dt);
        }
    }
}
