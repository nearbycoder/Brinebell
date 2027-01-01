using UnityEngine;

namespace Brinebell
{
    public static class Lagoon
    {
        public static void Build(Transform parent)
        {
            var rng = new System.Random(70419);
            Sand(parent, rng);

            // Distant reef. Leave a low saddle behind the first arch.
            for (int i = 0; i < 24; i++)
            {
                float yaw = 15f * i;
                float h = i == 0 ? 3f : rng.Next(6, 19);
                At(parent, yaw, "stone", "205075", 0, h * .4f, 37, 12, h * 1.2f, 8);
                At(parent, yaw, "stone", "197E91", 2, h * .23f, 33, 10, h * .84f, 7);
                if (i % 2 == 1)
                    At(parent, yaw, "ball", "27B7B0", 2, h * .59f, 32, 8, 1.7f, 6);
            }

            Arch(parent, 0, 1.16f);
            Arch(parent, 108, .86f);
            Arch(parent, 252, 1);

            for (int i = 0; i < 10; i++)
            {
                float yaw = 18 + 36 * i + rng.Next(-3, 4);
                float h = rng.Next(30, 57) * .1f;
                At(parent, yaw, "stone", "204366", 0, h * .32f, 26, 11, h * 1.4f, 8);
                At(parent, yaw, "ball", "139B99", 0, h - .54f, 25, 9, 1.65f, 6);
                At(parent, yaw, "stone", "236485", -3, .85f, 23.6f, 5, 3.5f, 4);
                At(parent, yaw, "ball", "57DDC2", -3, 2.27f, 23.4f, 4.5f, .85f, 3.4f);

                if (i % 3 == 2)
                    Sponges(parent, yaw, h);
                else
                    Fan(parent, yaw, h, .84f + .1f * (i % 4), i % 2 == 0);
                Grass(parent, yaw, rng, i % 2 == 0 ? 1 : -1);
            }
        }

        static void Sand(Transform p, System.Random rng)
        {
            At(p, 0, "drum", "29B9B3", 0, -1.1f, 0, 84, 2, 84);
            At(p, 0, "drum", "F5CE89", 0, -.55f, 0, 57, 1.1f, 57);
            for (int i = 0; i < 24; i++)
            {
                float yaw = i * 137.5f;
                float r = 4 + i * .84f;
                float w = rng.Next(86, 144) * .1f;
                float h = rng.Next(23, 44) * .01f;
                At(p, yaw, "ball", i % 3 == 0 ? "F9DA98" : "FFE0A1", 0, 0, r, w, 2 * h, 6);
                At(p, yaw, "ball", "FFF0BD", -.6f, h - .045f, r - .46f, w * .49f, .16f, .56f);
            }
        }

        static void Arch(Transform p, float yaw, float s)
        {
            // Overlapping voussoirs follow the tangent of a half circle.
            for (int i = -4; i <= 4; i++)
            {
                float tilt = 22.5f * i;
                float t = tilt * Mathf.Deg2Rad;
                float x = -7 * Mathf.Sin(t) * s;
                float y = (3 + 7 * Mathf.Cos(t)) * s;
                string rock = i % 2 == 0 ? "186780" : "195477";
                At(p, yaw, "stone", rock, x, y, 29, 5 * s, 3.7f * s, 5, tilt);
                if (i % 2 == 0 && i != -4 && i != 4)
                    At(p, yaw, "ball", "46D7BB", x * 1.2f, y * 1.2f - .6f * s, 28.6f,
                        4.8f * s, 1.3f * s, 4, tilt);
            }
            for (int side = -1; side <= 1; side += 2)
                At(p, yaw, "stone", "203F67", side * 7 * s, s, 29, 7 * s, 7 * s, 7);
        }

        static void Fan(Transform p, float yaw, float h, float s, bool red)
        {
            string stem = red ? "F04940" : "FF892D";
            string bloom = red ? "FF8871" : "FFD453";
            for (int i = -2; i <= 2; i++)
            {
                float tilt = i * 28;
                float t = tilt * Mathf.Deg2Rad;
                float dx = -Mathf.Sin(t) * s;
                float dy = Mathf.Cos(t) * s;
                float y = h - .25f;
                At(p, yaw, "ball", stem, 2 * dx, y + 2 * dy, 24.6f, .94f * s, 5 * s, 1, tilt);
                At(p, yaw, "ball", bloom, 4 * dx, y + 4 * dy, 24.6f, .97f * s, 1.5f * s, 1, tilt);
                if (i != 0)
                {
                    float fork = tilt - Mathf.Sign(i) * 46;
                    float x = 2.4f * dx - .82f * s * Mathf.Sin(fork * Mathf.Deg2Rad);
                    float tip = y + 2.4f * dy + .82f * s * Mathf.Cos(fork * Mathf.Deg2Rad);
                    At(p, yaw, "ball", bloom, x, tip, 24.6f, .6f * s, 2.1f * s, .65f, fork);
                }
            }
        }

        static void Sponges(Transform p, float yaw, float h)
        {
            for (int i = -1; i <= 1; i++)
            {
                float x = i * 1.5f;
                float y = h + 2.6f - i * 1.1f;
                At(p, yaw, "drum", "DA525A", x, (h + y - 1) / 2, 24.5f, 1.45f, y - h + 1, 1.45f);
                At(p, yaw, "ring", "FFB456", x, y, 24.5f, 1.85f, .6f, 1.85f);
                At(p, yaw, "drum", "773657", x, y, 24.5f, 1.3f, .12f, 1.3f);
            }
        }

        static void Grass(Transform p, float yaw, System.Random rng, int current)
        {
            // Each blade bends back at the joint to suggest a passing swell.
            for (int i = -2; i <= 2; i++)
            {
                float tilt = current * 14 - 9 * i;
                float len = rng.Next(17, 34) * .1f;
                float x = 2.9f + .47f * i;
                float dx = -len * Mathf.Sin(tilt * Mathf.Deg2Rad);
                float dy = len * Mathf.Cos(tilt * Mathf.Deg2Rad);
                At(p, yaw, "ball", "07988B", x + dx / 2, dy / 2, 21.8f, .8f, len + .55f, .5f, tilt);
                float bend = tilt - 31 * current;
                float tipX = x + dx - .45f * len * Mathf.Sin(bend * Mathf.Deg2Rad);
                float tipY = dy + .45f * len * Mathf.Cos(bend * Mathf.Deg2Rad);
                At(p, yaw, "drop", i % 2 == 0 ? "67E7A6" : "B2EB78",
                    tipX, tipY, 21.8f, .84f, len * 1.18f, .55f, bend);
            }
        }

        // x follows the shoreline, z points out from the pool.
        static void At(Transform p, float yaw, string shape, string color,
            float x, float y, float z, float w, float h, float d, float tilt = 0)
        {
            float t = yaw * Mathf.Deg2Rad;
            float sin = Mathf.Sin(t);
            float cos = Mathf.Cos(t);
            Part.Put(p, shape, color, x * cos + z * sin, y, z * cos - x * sin,
                w, h, d, 0, yaw, tilt);
        }
    }
}
