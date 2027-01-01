using UnityEngine;

namespace Brinebell
{
    public sealed class Swimmer : MonoBehaviour
    {
        private const float Radius = 18f;
        private const float SprintMultiplier = 1.6f;
        private const float Response = 12f;

        private float yaw;
        private float pitch;
        private Vector3 velocity;

        public float Speed { get; private set; }

        public void ResetPose()
        {
            yaw = pitch = Speed = 0f;
            velocity = Vector3.zero;
            transform.SetPositionAndRotation(new Vector3(0f, 4f, -13f), Quaternion.identity);
        }

        public void Swim(float dt, float speed, float sensitivity, Vector2 stick, Vector2 lookDelta, float lift)
        {
            if (dt <= 0f)
            {
                Speed = 0f;
                return;
            }

            yaw = (yaw + lookDelta.x * sensitivity) % 360f;
            pitch = Mathf.Clamp(pitch - lookDelta.y * sensitivity, -87f, 87f);
            Quaternion look = Quaternion.Euler(pitch, yaw, 0f);

            Vector3 local = new Vector3(stick.x + Axis(KeyCode.D, KeyCode.A), 0f, stick.y + Axis(KeyCode.W, KeyCode.S));
            Vector3 direction = look * local + Vector3.up * (lift + Axis(KeyCode.Space, KeyCode.LeftControl) - (Input.GetKey(KeyCode.C) ? 1f : 0f));
            bool sprint = stick.sqrMagnitude > .95f || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            Vector3 target = Vector3.ClampMagnitude(direction, 1) * speed * (sprint ? SprintMultiplier : 1f);

            // Integrate exponential easing over the frame for consistent glide at any frame rate.
            Vector3 start = transform.position;
            float blend = 1f - Mathf.Exp(-Response * dt);
            Vector3 delta = (target - velocity) * blend;
            Vector3 next = start + (target * dt - delta / Response);
            velocity += delta;

            if (next.y < 1f || next.y > 13f)
            {
                next.y = Mathf.Clamp(next.y, 1f, 13f);
                velocity.y = 0f;
            }

            Vector3 radial = new Vector3(next.x, 0f, next.z);
            if (radial.sqrMagnitude > Radius * Radius)
            {
                Vector3 normal = radial.normalized;
                next.x = normal.x * Radius;
                next.z = normal.z * Radius;
                // Keep tangential motion so the swimmer slides along the edge.
                velocity -= normal * Mathf.Max(0f, Vector3.Dot(velocity, normal));
            }

            transform.SetPositionAndRotation(next, look);
            Speed = (next - start).magnitude / dt;
        }

        private static float Axis(KeyCode positive, KeyCode negative)
        {
            return (Input.GetKey(positive) ? 1f : 0f) - (Input.GetKey(negative) ? 1f : 0f);
        }
    }
}
