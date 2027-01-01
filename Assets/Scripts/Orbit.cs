using UnityEngine;

namespace Brinebell
{
    public static class Orbit
    {
        private const string Pearl = "FFF1C3";
        private const string Mango = "FFBA39";
        private const string Foam = "82FFF0";
        private const string Lagoon = "10BCBC";
        private const string Petrol = "123257";

        public static void Build(Transform parent)
        {
            var rng = new System.Random(71309);
            Ocean(parent, rng);
            Gate(parent);
            World(parent, -47f, 14f, 9.4f, -24f, "F65F42", Mango);
            World(parent, 52f, 8.5f, 6.8f, 32f, Lagoon, Foam);
            World(parent, 144f, 13f, 10.6f, -14f, "8953CC", "FF8E92");
            World(parent, -126f, 9f, 7.6f, 22f, "FF9239", Pearl);
            Belt(parent, rng, false);
            Belt(parent, rng, true);
            Stars(parent, rng);
        }

        private static float Range(System.Random rng, float low, float high)
        {
            return low + (high - low) * (float)rng.NextDouble();
        }

        private static void Ocean(Transform p, System.Random rng)
        {
            Part.Put(p, "drum", "101435", 0, -0.3f, 0, 76, 0.6f, 76);
            Part.Put(p, "ring", "192250", 0, 0, 0, 68, 0.14f, 68);
            Part.Put(p, "ring", "142048", 0, 0, 0, 44, 0.1f, 44);

            // Four curling trails of starlight skim the surface.
            for (int arm = 0; arm < 4; arm++)
            {
                for (int i = 0; i < 11; i++)
                {
                    float r = 2f + i * 1.75f + Range(rng, -0.65f, 0.65f);
                    float yaw = arm * 90 + i * 11 + Range(rng, -5, 5);
                    float x = r * Mathf.Sin(yaw * Mathf.Deg2Rad);
                    float z = r * Mathf.Cos(yaw * Mathf.Deg2Rad);
                    float w = Range(rng, 0.3f, 1.45f);
                    bool glint = i == 3 || i == 8;
                    Part.Put(p, "gem", glint ? "54BFCF" : "315190", x, 0.055f, z,
                        w, 0.09f, 0.19f, 0, yaw);
                    if (glint)
                        Part.Put(p, "gem", Foam, x, 0.06f, z, 0.13f, 0.1f, 0.65f, 0, yaw);
                }
            }
        }

        private static void Gate(Transform p)
        {
            // Each arch stone has a bronze backing, gilt face and inset enamel.
            const float centerY = 13.25f;
            for (int i = 0; i < 24; i++)
            {
                float angle = i * 15f;
                float dx = Mathf.Sin(angle * Mathf.Deg2Rad);
                float dy = Mathf.Cos(angle * Mathf.Deg2Rad);
                if (i == 3 || i == 4 || i == 10 || i == 16 || i == 21)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        float r = 10.3f + j * (i % 2 == 0 ? 1.3f : -1.3f);
                        Part.Put(p, "stone", j == 0 ? Mango : "D88739",
                            r * dx + j * dy, centerY + r * dy - j * dx, 29 + j,
                            0.65f, j == 0 ? 1.5f : 0.8f, 0.85f, j * 31, 28, 27 - angle);
                    }
                    continue;
                }

                bool key = i % 6 == 0;
                bool loose = i == 5 || i == 15 || i == 22;
                float radius = loose ? 11.25f : 10.3f;
                float x = radius * dx;
                float y = centerY + radius * dy;
                float z = loose ? 27.8f : 29;
                float roll = loose ? 13 - angle : -angle;
                float height = key ? 3.25f : 2.15f;
                Part.Put(p, "box", "884126", x, y, z, 2.58f, height, 1.75f, 0, 0, roll);
                Part.Put(p, "box", i % 2 == 0 ? Mango : "EE9632", x, y, z - 0.91f,
                    2.45f, height - 0.16f, 0.55f, 0, 0, roll);
                Part.Put(p, "gem", key ? Petrol : "FFE49A", x, y, z - 1.2f,
                    key ? 2.18f : 1.2f, key ? 2.9f : 0.46f, 0.42f, 0, 0, roll);
                if (key)
                {
                    Part.Put(p, "gem", Lagoon, x, y, z - 1.4f, 1.54f, 2.24f, 0.64f, 0, 0, roll);
                    Part.Put(p, "ball", Pearl, x, y, z - 1.7f, 0.68f, 0.68f, 0.36f);
                    Part.Put(p, "cone", Mango, x + dx * 2, y + dy * 2, z,
                        1.65f, 1.35f, 1.45f, 0, 0, roll);
                }
            }

            for (int i = -1; i <= 1; i++)
                Part.Put(p, "drop", i == 0 ? Pearl : Mango, i * 1.85f, centerY + 13.8f - i * i, 29,
                    0.92f, i == 0 ? 3.9f : 2.6f, 0.92f, 0, 0, -i * 26);
        }

        private static void World(Transform p, float yaw, float y, float d, float tilt,
            string body, string stripe)
        {
            float sin = Mathf.Sin(yaw * Mathf.Deg2Rad);
            float cos = Mathf.Cos(yaw * Mathf.Deg2Rad);
            float x = 31 * sin;
            float z = 31 * cos;
            Part.Put(p, "ball", body, x, y, z, d, d, d);
            Part.Put(p, "drum", stripe, x, y, z, d * 1.01f, d * 0.13f, d * 1.01f, -18, yaw, tilt);
            Part.Put(p, "ring", stripe, x, y, z, d * 1.72f, d * 0.045f, d * 1.72f, -18, yaw, tilt);
            Part.Put(p, "ring", Pearl, x, y, z, d * 1.43f, d * 0.06f, d * 1.43f, -18, yaw, tilt);

            // A trio of storm spots on the hemisphere facing the arena.
            for (int i = -1; i <= 1; i++)
            {
                float u = i * d * 0.135f;
                float v = d * (0.29f - i * 0.045f);
                float depth = Mathf.Cos(i * 0.32f) * d * 0.39f + i * d * 0.035f;
                float size = d * (0.14f - i * 0.045f);
                Part.Put(p, "ball", stripe, x + u * cos - depth * sin, y + v,
                    z - u * sin - depth * cos, size, size, size);
            }

            float side = tilt > 0 ? 0.78f : -0.78f;
            Part.Put(p, "stone", Pearl, x + d * side * cos, y + d * 0.68f,
                z - d * side * sin, d * 0.23f, d * 0.23f, d * 0.23f);
            Part.Put(p, "ball", body, x - d * side * cos, y - d * 0.43f,
                z + d * side * sin, d * 0.13f, d * 0.13f, d * 0.13f);
        }

        private static void Belt(Transform p, System.Random rng, bool high)
        {
            // Leave a break in both currents across the gate.
            for (int i = 0; i < 18; i++)
            {
                float yaw = 27 + i * 18 + (high ? 4 : -4);
                float a = yaw * Mathf.Deg2Rad;
                float r = Range(rng, 24, 26);
                float x = r * Mathf.Sin(a);
                float z = r * Mathf.Cos(a);
                float y = high ? 18 + 4 * Mathf.Sin(2 * a) : 3.9f + 1.8f * Mathf.Cos(3 * a);
                float size = Range(rng, 1.25f, 3.1f);
                float roll = Range(rng, -35, 35);
                Part.Put(p, "stone", high ? "494387" : "263A6B", x, y, z,
                    size * 1.35f, size, size, 18, yaw, roll);
                Part.Put(p, "stone", high ? "8764B6" : "30688A", x, y + size * 0.27f, z,
                    size, size * 0.64f, size * 0.87f, 22, yaw, roll);
                if (i % 2 == 0)
                    Part.Put(p, "gem", high ? Mango : Foam, x, y + size * 0.65f, z,
                        size * 0.43f, size * 0.86f, size * 0.4f, -16, yaw, roll);
                for (int j = 1; j <= 2; j++)
                {
                    float b = a + j * 0.105f;
                    float w = Range(rng, 0.38f, 1.16f);
                    Part.Put(p, "stone", j == 1 ? "585392" : "78C8DC",
                        r * Mathf.Sin(b), y + Range(rng, -1.2f, 1.2f), r * Mathf.Cos(b),
                        w, w * 0.86f, w * 1.3f, roll, yaw, 47);
                }
            }
        }

        private static void Stars(Transform p, System.Random rng)
        {
            for (int i = 0; i < 60; i++)
            {
                float yaw = i * 6 + Range(rng, -2, 2);
                float x = 40 * Mathf.Sin(yaw * Mathf.Deg2Rad);
                float z = 40 * Mathf.Cos(yaw * Mathf.Deg2Rad);
                float y = Range(rng, 2, 32);
                float w = Range(rng, 0.24f, 0.62f);
                if (i % 4 == 0)
                {
                    Part.Put(p, "gem", Pearl, x, y, z, w, w * 4, w, 0, yaw);
                    Part.Put(p, "gem", Pearl, x, y, z, w * 3, w, w, 0, yaw);
                }
                else
                    Part.Put(p, "ball", i % 2 == 0 ? Foam : Pearl, x, y, z, w, w, w);
            }
        }
    }
}
