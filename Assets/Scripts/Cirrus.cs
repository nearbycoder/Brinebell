using UnityEngine;

namespace Brinebell
{
    public static class Cirrus
    {
        const string Ink = "24365C", Jade = "138B89", Foam = "A2EBC5";
        const string Red = "F45435", Gold = "FFB52C", Cream = "FFF1C9";

        // Local X follows the horizon. Negative Z faces the swim area.
        struct Cluster
        {
            readonly Transform parent;
            readonly float yaw, sin, cos, radius, height, scale;

            public Cluster(Transform parent, float yaw, float radius, float height, float scale)
            {
                this.parent = parent;
                this.yaw = yaw;
                this.radius = radius;
                this.height = height;
                this.scale = scale;
                sin = Mathf.Sin(yaw * Mathf.Deg2Rad);
                cos = Mathf.Cos(yaw * Mathf.Deg2Rad);
            }

            public void Put(string shape, string color, float x, float y, float z,
                float width, float tall, float depth, float roll = 0f, float pitch = 0f)
            {
                float r = radius + z * scale;
                Part.Put(parent, shape, color, r * sin + x * scale * cos, height + y * scale,
                    r * cos - x * scale * sin, width * scale, tall * scale, depth * scale,
                    pitch, yaw, roll);
            }
        }

        public static void Build(Transform parent)
        {
            var rng = new System.Random(90317);
            CloudSea(parent, rng);

            for (int i = 0; i < 6; i++)
            {
                float yaw = 16f + i * 60f + Range(rng, -5f, 5f);
                float height = (i % 2 == 0 ? 8.5f : 12.5f) + Range(rng, -1f, 1f);
                float scale = i == 0 ? 1.18f : Range(rng, 0.8f, 1.1f);
                var island = new Cluster(parent, yaw, Range(rng, 26.5f, 29f), height, scale);
                Shrine(island, rng, i % 2 == 0 ? 1 : -1);
            }
        }

        static float Range(System.Random rng, float min, float max)
        {
            return min + (max - min) * (float)rng.NextDouble();
        }

        static void CloudSea(Transform parent, System.Random rng)
        {
            // Overlapping scallops crest at or below zero across the entire floor.
            Part.Put(parent, "ball", "EA928E", 0, -4, 0, 82, 6, 82);
            Part.Put(parent, "ball", "FFE0B9", 0, -3, 0, 14, 6, 12);
            for (int row = 1; row <= 3; row++)
            {
                int count = row * 4 + 2;
                for (int i = 0; i < count; i++)
                {
                    float yaw = (i + row * 0.37f) * 360f / count;
                    var puff = new Cluster(parent, yaw, row * 7f, 0, 1);
                    float width = Range(rng, 11f, 15f);
                    puff.Put("ball", i % 3 == 0 ? "FFBC9F" : "FFCEA9",
                        0, Range(rng, -3.4f, -3.1f), 0, width, 6, 12);
                    puff.Put("ball", "FFE4BF", -2.4f, -2, -1.4f, width * 0.62f, 4, 6);
                }
            }

            for (int i = 0; i < 14; i++)
            {
                var bank = new Cluster(parent, i * 360f / 14f, 33f, 0, 1);
                float crest = Range(rng, 3.5f, 9f);
                bank.Put("ball", "F4978B", 0, -0.6f, 0, 20, 7, 12);
                bank.Put("ball", "FFB595", 0, crest * 0.38f, 1, 11, crest * 1.24f, 9);
                bank.Put("ball", "FFD5AB", -5, 1.3f, -1, 9, 6, 8);
                bank.Put("ball", "FFCAA2", 5, 1.7f, 0, 8, 7, 8);
                bank.Put("ball", "FFE4C3", -1, crest * 0.72f, 0, 8, crest * 0.7f, 7);
                bank.Put("ball", "FFE9CC", 1, 1.5f, -4, 12, 2.8f, 5);
            }
        }

        static void Shrine(Cluster c, System.Random rng, int side)
        {
            c.Put("stone", Ink, 0, -1.6f, 0, 9, 4, 6.4f);
            for (int i = -1; i <= 1; i++)
            {
                float length = Range(rng, 3f, 5f);
                c.Put("stone", i == 0 ? "176276" : Jade, i * 2.6f, -1.8f, -0.6f,
                    3.3f, length, 4, i * -14f);
            }
            c.Put("ball", "4BC9AA", 0, -0.68f, 0, 10.5f, 2, 7.6f);
            c.Put("ball", Foam, 0, -0.32f, 0, 10, 1, 7.4f);
            c.Put("box", Cream, 0, 0.12f, -0.4f, 5.6f, 0.4f, 3);

            for (int s = -1; s <= 1; s += 2)
            {
                c.Put("drop", Jade, s * 3.8f, 0.65f, -0.6f, 1, 2.2f, 1, -31 * s);
                c.Put("drop", "76D673", s * 3.2f, 0.44f, -1, 0.8f, 1.6f, 0.9f, 20 * s);
                c.Put("drum", Ink, s * 2.2f, 0.52f, 0, 0.97f, 0.55f, 0.97f);
                c.Put("drum", Red, s * 2.2f, 2.5f, 0, 0.57f, 3.6f, 0.57f);
                c.Put("drum", Gold, s * 2.2f, 3.93f, 0, 0.75f, 0.28f, 0.75f);
                c.Put("box", Ink, s * 3.32f, 4.94f, 0, 1.7f, 0.54f, 1.6f, 23 * s);
                Pennant(c, s * 3.65f, (s == side ? 8.8f : 6.9f) + Range(rng, 0, 0.6f),
                    s == side ? Red : Jade);
            }

            c.Put("box", Cream, 0, 4.29f, 0, 6.1f, 0.48f, 1.35f);
            c.Put("box", Ink, 0, 4.68f, 0, 5.7f, 0.58f, 1.6f);
            c.Put("gem", Gold, 0, 5.08f, 0, 1.1f, 1.6f, 1.1f);
            c.Put("ring", "37C6BB", 0, 2.34f, 0.42f, 3.86f, 0.46f, 3.86f, 0, 90);
            Bell(c, 0, 2.2f, -0.24f, 4.2f, 1);
            Bell(c, side * 2.9f, -4.95f, -1.2f, -1.2f, 0.68f);
        }

        static void Pennant(Cluster c, float x, float top, string color)
        {
            c.Put("drum", Ink, x, (top - 0.4f) / 2, 1.1f, 0.16f, top + 0.4f, 0.16f);
            c.Put("gem", Gold, x, top + 0.2f, 1.1f, 0.52f, 0.92f, 0.52f);
            c.Put("box", color, x + 0.81f, top - 0.65f, 1.1f, 1.75f, 1, 0.18f, -8);
            c.Put("box", Cream, x + 1.74f, top - 0.75f, 1.1f, 0.32f, 1, 0.19f, 6);
            c.Put("cone", color, x + 2.85f, top - 0.58f, 1.1f, 1, 2.08f, 0.23f, -81);
        }

        static void Bell(Cluster c, float x, float y, float z, float anchor, float size)
        {
            c.Put("drum", Ink, x, (anchor + y) / 2, z, 0.1f, anchor - y, 0.1f);
            c.Put("ring", Gold, x, y + 0.8f * size, z, 0.61f * size, 0.19f * size, 0.61f * size, 0, 90);
            c.Put("ball", Gold, x, y + 0.1f * size, z, 1.48f * size, 1.53f * size, 1.48f * size);
            c.Put("cone", Gold, x, y - 0.08f * size, z, 1.89f * size, 1.13f * size, 1.89f * size);
            c.Put("drum", "FFDC68", x, y - 0.67f * size, z, 2 * size, 0.22f * size, 2 * size);
            c.Put("drop", Red, x, y - 0.94f * size, z, 0.56f * size, 0.88f * size, 0.56f * size);
        }
    }
}
