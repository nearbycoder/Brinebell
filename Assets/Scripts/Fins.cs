using UnityEngine;

namespace Brinebell
{
    public sealed class Fins : MonoBehaviour
    {
        public bool Frenzy { get; set; }

        // Place both wrists on a plane in camera space.
        const float Depth = 0.15f;
        const float HalfHeight = Depth * 0.7265425f; // tan(72 degrees / 2)

        Camera view;
        struct Flipper
        {
            public Transform wrist;
            public Transform lightSpot;
            public Vector3 spotScale;
        }

        Flipper left, right;
        float phase, energy, stroke;
        bool closing;

        void Awake()
        {
            view = GetComponent<Camera>();
            left = Build(-1);
            right = Build(1);
            Pose(left, -1f, 0f);
            Pose(right, 1f, 0f);
        }

        Flipper Build(int side)
        {
            Transform wrist = new GameObject(side < 0 ? "Left flipper" : "Right flipper").transform;
            wrist.SetParent(transform, false);
            wrist.localScale = Vector3.one * (0.0084f * HalfHeight);

            // Mirror the drawing about the camera, keeping every mesh right-handed.
            Transform Add(string shape, string color, float inward, float up, float z,
                          float width, float length, float thickness, float tilt = 0f)
            {
                return Part.Put(wrist, shape, color, -side * inward, up, z,
                                width, length, thickness, 0f, 0f, side * tilt);
            }

            Add("ball", "182442", -6, -7,  0, 27, 68, 10, 42);
            Add("ball", "FFB932",  0,  0, -2, 31,  8, 12, 42);
            Add("ball", "113650", 15, 16, -1, 34, 48,  9, 44);
            Add("ball", "049597", 16, 17, -4, 29, 44,  6, 44);

            // Two membranes with a mango rim peeking past each scallop.
            Add("ball", "FFC052", 36, 24, 2, 27, 33, 4, 60);
            Add("ball", "FFC052", 24, 36, 2, 27, 33, 4, 30);
            Add("ball", "FF6039", 34, 23, 1, 25, 31, 4, 60);
            Add("ball", "FF6039", 23, 34, 1, 25, 31, 4, 30);

            Add("ball", "14CDB9", 34, 17, -1, 11, 42, 8, 76);
            Add("ball", "17DDC0", 32, 32, -1, 12, 44, 8, 45);
            Add("ball", "14CDB9", 16, 34, -1, 11, 40, 8, 13);
            Add("drop", "FFF0C2", 57, 23, -1.5f, 8, 17, 6, 69);
            Add("drop", "FFF0C2", 50, 50, -1.5f, 9, 18, 6, 45);
            Add("drop", "FFF0C2", 21, 56, -1.5f, 8, 17, 6, 19);

            Transform spot = Add("ball", "BAFFEB", 21, 20, -6.7f, 6, 6, 2);
            Add("ball", "BAFFEB", 12, 22, -6.6f, 4, 4, 2);
            Add("ball", "BAFFEB", 21, 11, -6.6f, 4, 4, 2);
            return new Flipper { wrist = wrist, lightSpot = spot, spotScale = spot.localScale };
        }

        public void Snap()
        {
            closing = true;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            energy = Mathf.MoveTowards(energy, Frenzy ? 1f : 0f, dt * 5f);
            phase = Mathf.Repeat(phase + dt * (2.3f + 5f * energy), 2f * Mathf.PI);

            // Retrigger from the current pose, with a fast catch and slower release.
            stroke = Mathf.MoveTowards(stroke, closing ? 1f : 0f, dt * (closing ? 14f : 4.5f));
            if (stroke >= 1f)
                closing = false;

            float reach = Mathf.SmoothStep(0f, 1f, stroke);
            Pose(left, -1f, reach);
            Pose(right, 1f, reach);
        }

        void Pose(Flipper fin, float side, float reach)
        {
            float beat = phase + side * 0.45f;
            float lift = Mathf.Sin(beat) * (1f + energy);
            float sweep = Mathf.Cos(beat) * (1f + energy);
            float x = Mathf.Lerp(0.85f * view.aspect + 0.018f * sweep, 0.68f, reach);
            float y = -0.99f + 0.016f * lift + 0.09f * reach;

            fin.wrist.localPosition = new Vector3(side * x * HalfHeight, y * HalfHeight, Depth);
            fin.wrist.localRotation = Quaternion.Euler(2f * lift, 0f, side * (2f * sweep - 7f * reach));

            float pulse = 0.08f * Mathf.Sin(beat * 2f) + 0.22f * energy + 0.18f * reach;
            fin.lightSpot.localScale = fin.spotScale * (1f + pulse);
        }
    }
}
