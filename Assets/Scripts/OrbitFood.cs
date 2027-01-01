using UnityEngine;

namespace Brinebell
{
    public static class OrbitFood
    {
        public static void Build(Transform parent, int kind)
        {
            switch (kind)
            {
                case 0: CometDrop(parent); break;
                case 1: GasPeach(parent); break;
                case 2: StarfruitSun(parent); break;
                case 3: BellMoon(parent); break;
            }
        }

        private static void CometDrop(Transform parent)
        {
            Part.Put(parent, "stone", "238FCE", 0, 0, 0, 1.56f, 1.56f, 1.56f);

            // A fan of pulled sugar, longest at the center of the tail.
            Part.Put(parent, "gem", "7761E8", 0.17f, 0.66f, 0.12f, 0.52f, 1.02f, 0.54f, 0, 0, -7);
            Part.Put(parent, "gem", "5146C0", 0.65f, 0.18f, 0.07f, 0.55f, 1.06f, 0.56f, 0, 0, -79);
            Part.Put(parent, "gem", "3EEADF", 0.55f, 0.58f, 0, 0.74f, 1.62f, 0.83f, 0, 0, -44);
            Part.Put(parent, "gem", "C4FFF1", 0.45f, 0.57f, -0.27f, 0.32f, 1.05f, 0.34f, 0, 0, -39);
            Part.Put(parent, "gem", "64FCFF", 0.04f, 0.53f, -0.38f, 0.31f, 0.92f, 0.36f, 0, 0, -14);
            Part.Put(parent, "gem", "29CBDC", 0.54f, 0.14f, -0.36f, 0.37f, 0.93f, 0.42f, 0, 0, -69);
            Part.Put(parent, "gem", "6756D5", -0.34f, -0.46f, 0.04f, 0.65f, 0.81f, 0.86f, 0, 0, -37);

            // Diamond candy inset with a four-point glint.
            Part.Put(parent, "gem", "36E2EA", -0.13f, 0.02f, -0.69f, 0.99f, 1.19f, 0.46f, 0, 0, -24);
            Part.Put(parent, "gem", "FFF9D9", -0.13f, 0.02f, -0.87f, 0.16f, 0.69f, 0.16f, 0, 0, -12);
            Part.Put(parent, "gem", "FFF9D9", -0.13f, 0.02f, -0.87f, 0.51f, 0.16f, 0.16f, 0, 0, -12);
            Part.Put(parent, "gem", "FFBE37", 0.37f, -0.27f, -0.61f, 0.23f, 0.37f, 0.23f, 0, 0, -18);
            Part.Put(parent, "gem", "FFF5AB", 0.14f, -0.48f, -0.59f, 0.12f, 0.2f, 0.14f, 0, 0, -18);
        }

        private static void GasPeach(Transform parent)
        {
            Part.Put(parent, "ball", "EB4236", 0, 0, 0, 1.47f, 1.46f, 1.46f);
            Part.Put(parent, "ball", "FF8951", -0.23f, 0.03f, -0.05f, 1.17f, 1.55f, 1.47f, 0, 0, 11);
            Part.Put(parent, "ball", "FF543D", 0.25f, 0.03f, -0.04f, 1.15f, 1.55f, 1.46f, 0, 0, -12);
            Part.Put(parent, "drum", "663046", 0.02f, 0.8f, 0, 0.11f, 0.34f, 0.11f, 0, 0, -14);
            Part.Put(parent, "drop", "058D83", 0.29f, 0.85f, 0, 0.32f, 0.71f, 0.24f, 0, 0, -66);
            Part.Put(parent, "drop", "9DEB61", -0.18f, 0.89f, -0.03f, 0.27f, 0.57f, 0.22f, 0, 0, 49);

            // Two layers of sherbet on the same tilted orbit.
            Part.Put(parent, "ring", "D94473", 0, -0.04f, 0, 2.2f, 0.17f, 2.2f, -22, 0, 18);
            Part.Put(parent, "ring", "FFD455", 0, 0.025f, 0, 2.18f, 0.14f, 2.18f, -22, 0, 18);
            Part.Put(parent, "ball", "FFF4B2", 0.91f, 0.24f, -0.31f, 0.19f, 0.19f, 0.19f);
            Part.Put(parent, "ball", "FFF4B2", -0.86f, -0.39f, -0.35f, 0.12f, 0.12f, 0.12f);
            Part.Put(parent, "ball", "FFE7A4", -0.41f, 0.4f, -0.65f, 0.13f, 0.29f, 0.1f, 27, -24, -32);
            Part.Put(parent, "ball", "FFF1C6", -0.51f, 0.22f, -0.65f, 0.09f, 0.09f, 0.09f);
            Part.Put(parent, "ball", "FFD35A", 0.32f, 0.13f, -0.76f, 0.1f, 0.1f, 0.08f);
            Part.Put(parent, "ball", "FFD35A", 0.43f, 0.22f, -0.71f, 0.07f, 0.07f, 0.07f);
        }

        private static void StarfruitSun(Transform parent)
        {
            Part.Put(parent, "ball", "FFAD18", 0, 0, 0, 1.48f, 1.48f, 1.48f);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72f;
                float x = -Mathf.Sin(angle * Mathf.Deg2Rad);
                float y = Mathf.Cos(angle * Mathf.Deg2Rad);
                float between = (angle + 36f) * Mathf.Deg2Rad;
                Part.Put(parent, "cone", "FF6326", x * 0.78f, y * 0.78f, 0,
                    0.52f, 0.7f, 0.56f, 0, 0, angle);
                Part.Put(parent, "cone", "FFDA29", -Mathf.Sin(between) * 0.74f, Mathf.Cos(between) * 0.74f, 0,
                    0.35f, 0.47f, 0.39f, 0, 0, angle + 36f);

                // Five tapering segments and toasted seeds on the cut face.
                Part.Put(parent, "drop", "FFF181", x * 0.3f, y * 0.3f, -0.61f,
                    0.37f, 0.73f, 0.33f, 0, 0, angle);
                Part.Put(parent, "drop", "753044", x * 0.24f, y * 0.24f, -0.77f,
                    0.088f, 0.17f, 0.075f, 0, 0, angle + 180f);
            }
            Part.Put(parent, "ball", "FFFAD6", 0, 0, -0.75f, 0.27f, 0.27f, 0.12f);
        }

        private static void BellMoon(Transform parent)
        {
            const string ink = "193451";
            Part.Put(parent, "ball", "A5F4E4", 0, 0, 0, 1.86f, 1.86f, 1.86f);
            Crater(parent, -44, 33, 0.39f);
            Crater(parent, -63, 12, 0.2f);
            Crater(parent, 57, -31, 0.33f);
            Crater(parent, 146, 20, 0.46f);

            for (int side = -1; side <= 1; side += 2)
            {
                Part.Put(parent, "ball", ink, side * 0.28f, -0.065f, -0.885f, 0.15f, 0.055f, 0.058f, 0, -side * 18, 0);
                Part.Put(parent, "ball", ink, side * 0.19f, -0.035f, -0.91f, 0.14f, 0.054f, 0.055f, 0, -side * 12, -side * 32);
                Part.Put(parent, "ball", ink, side * 0.37f, -0.035f, -0.85f, 0.15f, 0.054f, 0.055f, 0, -side * 24, side * 32);
                Part.Put(parent, "ball", "FF9181", side * 0.43f, -0.19f, -0.8f, 0.21f, 0.105f, 0.07f, -12, -side * 28, 0);
            }
            Part.Put(parent, "ball", ink, 0, -0.213f, -0.905f, 0.095f, 0.127f, 0.055f);

            // Gold crescent clasp with two tapered horns and a dangling pearl.
            Part.Put(parent, "ball", "FFBD19", 0.245f, 0.575f, -0.66f, 0.22f, 0.41f, 0.2f, 0, 0, 45);
            Part.Put(parent, "ball", "FFCA27", 0.175f, 0.74f, -0.64f, 0.17f, 0.35f, 0.18f, 0, 0, 4);
            Part.Put(parent, "ball", "FFCA27", 0.41f, 0.505f, -0.66f, 0.35f, 0.17f, 0.18f, 0, 0, 4);
            Part.Put(parent, "drop", "FFDB3D", 0.56f, 0.55f, -0.66f, 0.13f, 0.37f, 0.13f, 0, 0, -57);
            Part.Put(parent, "drop", "FFDB3D", 0.22f, 0.89f, -0.64f, 0.13f, 0.37f, 0.13f, 0, 0, -33);
            Part.Put(parent, "ball", "FFF5BD", 0.3f, 0.365f, -0.8f, 0.16f, 0.16f, 0.16f);
        }

        private static void Crater(Transform parent, float longitude, float latitude, float size)
        {
            // The ring's local Y axis points out of the spherical surface.
            float yaw = -longitude;
            float tilt = latitude - 90f;
            Vector3 normal = Quaternion.Euler(tilt, yaw, 0) * Vector3.up;
            Vector3 rim = normal * (0.93f - size * size * 0.1f);
            Vector3 floor = normal * 0.924f;
            Part.Put(parent, "ring", "62D8CB", rim.x, rim.y, rim.z, size, size * 0.25f, size, tilt, yaw);
            Part.Put(parent, "ball", "3599A4", floor.x, floor.y, floor.z, size * 0.76f, 0.046f, size * 0.76f, tilt, yaw);
        }
    }
}
