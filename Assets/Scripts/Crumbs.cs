using UnityEngine;

namespace Brinebell
{
    public sealed class Crumbs : MonoBehaviour
    {
        private struct Crumb
        {
            public Transform View;
            public Vector3 Origin;
            public Vector3 Kick;
            public Vector3 Spin;
            public float Size;
            public float Age;
            public float Duration;
        }

        private readonly Crumb[] pool = new Crumb[54];
        private int next;

        private void Awake()
        {
            for (int i = 0; i < pool.Length; i++)
            {
                bool bubble = i % 3 == 0;
                Transform view = Part.Put(transform, bubble ? "ball" : "gem",
                    bubble ? "81F6EA" : "FFB937", 0f, 0f, 0f, 1f, 1f, 1f);
                view.gameObject.SetActive(false);
                pool[i].View = view;
            }
        }

        public void Burst(Vector3 worldPoint, Color color, bool swallowed)
        {
            int count = swallowed ? 18 : 9;
            float reach = Mathf.Max(0.065f, Vector3.Dot(worldPoint - transform.position, transform.forward));
            float phase = Random.value * Mathf.PI * 2f;

            for (int i = 0; i < count; i++)
            {
                int slot = next;
                next = (next + 1) % pool.Length;
                ref Crumb crumb = ref pool[slot];

                float angle = phase + i * (2f * Mathf.PI / count);
                Vector3 direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle) + 0.42f,
                    Random.Range(-0.25f, 0.15f));
                float spread = Random.Range(0.14f, 0.26f) * (swallowed ? 1.55f : 1f);
                crumb.Origin = worldPoint;
                crumb.Kick = transform.rotation * direction * (reach * spread);
                crumb.Spin = Random.onUnitSphere * Random.Range(220f, 540f);
                crumb.Size = Random.Range(0.018f, 0.04f) * (swallowed ? 1.25f : 1f);
                crumb.Age = 0f;
                crumb.Duration = Random.Range(0.34f, 0.51f) + (swallowed ? 0.1f : 0f);

                Color accent = slot % 3 == 0 ? new Color32(120, 255, 238, 255)
                    : new Color32(255, 191, 65, 255);
                Part.Tint(crumb.View, Color.Lerp(color, accent, Random.Range(0.12f, 0.72f)));
                Place(ref crumb, slot, 0f);
                crumb.View.gameObject.SetActive(true);
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f)
                return;

            for (int i = 0; i < pool.Length; i++)
            {
                ref Crumb crumb = ref pool[i];
                if (crumb.Duration <= 0f)
                    continue;

                crumb.Age += dt;
                if (crumb.Age >= crumb.Duration)
                    Hide(ref crumb);
                else
                    Place(ref crumb, i, crumb.Age / crumb.Duration);
            }
        }

        private void Place(ref Crumb crumb, int slot, float t)
        {
            Vector3 eye = transform.position;
            Vector3 forward = transform.forward;
            Vector3 mouth = eye + forward * 0.065f - transform.up * 0.022f;

            // The kick peaks at one quarter of the flight, then curls into the moving mouth.
            float left = 1f - t;
            float arc = 9.5f * t * left * left * left;
            Vector3 point = Vector3.Lerp(crumb.Origin, mouth, t * t) + crumb.Kick * arc;
            float depth = Vector3.Dot(point - eye, forward);
            if (depth < 0.055f)
            {
                point += forward * (0.055f - depth);
                depth = 0.055f;
            }

            // Scale by depth so nearby fragments never fill the view.
            float size = depth * crumb.Size * Mathf.Min(1f, left * 4f);
            Vector3 proportions = slot % 3 == 0 ? Vector3.one : new Vector3(0.72f, 1.6f, 0.62f);
            crumb.View.localScale = proportions * size;
            crumb.View.SetPositionAndRotation(point, Quaternion.Euler(crumb.Spin * (0.5f + crumb.Age)));
        }

        private static void Hide(ref Crumb crumb)
        {
            crumb.Duration = 0f;
            crumb.View.gameObject.SetActive(false);
        }

        public void Clear()
        {
            for (int i = 0; i < pool.Length; i++)
            {
                if (pool[i].Duration > 0f)
                    Hide(ref pool[i]);
            }
            next = 0;
        }
    }
}
