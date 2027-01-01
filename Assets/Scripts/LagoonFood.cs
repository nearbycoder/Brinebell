using UnityEngine;

namespace Brinebell
{
    public static class LagoonFood
    {
        private const string Cream = "FFF2BD";
        private const string Mango = "FFB229";
        private const string Coral = "FF503A";

        public static void Build(Transform parent, int kind)
        {
            switch (kind)
            {
                case 0: CitrusPearl(parent); break;
                case 1: BerryClam(parent); break;
                case 2: SunUrchin(parent); break;
                case 3: ConchCake(parent); break;
            }
        }

        private static void CitrusPearl(Transform parent)
        {
            Part.Put(parent, "ball", Mango, 0, 0, 0, 1.72f, 1.72f, 1.72f);

            // Raised peel stripes, tilted together around the fruit.
            Part.Put(parent, "ring", Coral, 0, 0, 0, 1.82f, .22f, 1.82f, 0, 0, 15);
            for (int side = -1; side <= 1; side += 2)
            {
                Part.Put(parent, "ring", Cream, -.05f * side, .19f * side, 0,
                    1.76f, .08f, 1.76f, 0, 0, 15);
                Part.Put(parent, "ring", "FF7521", -.11f * side, .41f * side, 0,
                    1.61f, .18f, 1.61f, 0, 0, 15);
                Part.Put(parent, "ring", "FFE96B", -.16f * side, .60f * side, 0,
                    1.30f, .11f, 1.30f, 0, 0, 15);
            }

            Part.Put(parent, "drop", "008E83", -.27f, .88f, 0, .32f, .69f, .20f, 0, 0, 58);
            Part.Put(parent, "drop", "4FEDAC", .11f, .91f, -.04f, .24f, .55f, .18f, 0, 0, -56);
            Part.Put(parent, "ball", "FF8021", -.08f, .83f, -.11f, .23f, .14f, .22f);
            Part.Put(parent, "ball", Cream, -.43f, .33f, -.72f, .18f, .25f, .13f, 27, 33, -28);
            Part.Put(parent, "ball", Cream, -.26f, .43f, -.73f, .10f, .10f, .10f);
        }

        private static void BerryClam(Transform parent)
        {
            Part.Put(parent, "ball", "E91860", 0, -.04f, -.13f, 1.49f, 1.46f, 1.49f);
            Part.Put(parent, "ball", "A12868", 0, -.60f, 0, 1.81f, .54f, 1.66f);
            Part.Put(parent, "ring", Cream, 0, -.48f, 0, 1.81f, .15f, 1.71f);

            // Paired scallops fan upward behind the berry and forward under it.
            for (int i = -3; i <= 3; i++)
            {
                float angle = i * 21f;
                float x = Mathf.Sin(angle * Mathf.Deg2Rad);
                float y = Mathf.Cos(angle * Mathf.Deg2Rad);
                string pink = i % 2 == 0 ? "FF9BB0" : "FF648D";
                Part.Put(parent, "ball", pink, .55f * x, .55f * y - .10f, .41f,
                    .51f, 1.27f, .50f, 0, 0, -angle);
                Part.Put(parent, "ball", pink, .53f * x, -.57f, -.53f * y,
                    .48f, .38f, 1.01f, 0, -angle, 0);
            }

            for (int i = -1; i <= 1; i++)
            {
                Part.Put(parent, "drop", "FFDA77", i * .33f, .11f, -.85f + .08f * i * i,
                    .10f, .18f, .09f, -10, -i * 25, -i * 12);
            }
            Part.Put(parent, "drop", Cream, -.17f, -.19f, -.84f, .10f, .17f, .09f, 10, 13, 6);
            Part.Put(parent, "drop", Cream, .17f, -.19f, -.84f, .10f, .17f, .09f, 10, -13, -6);
            Part.Put(parent, "ball", "FFF6E7", -.28f, .38f, -.68f, .19f, .25f, .10f, 35, 27, -33);
        }

        private static void SunUrchin(Transform parent)
        {
            Part.Put(parent, "stone", "FF8520", 0, 0, 0, 1.55f, 1.55f, 1.55f);
            for (int row = -1; row <= 1; row++)
            {
                float tilt = 90f - row * 44f;
                float radius = .79f * Mathf.Sin(tilt * Mathf.Deg2Rad);
                float height = .79f * Mathf.Cos(tilt * Mathf.Deg2Rad);
                int count = row == 0 ? 9 : 6;
                for (int i = 0; i < count; i++)
                {
                    float yaw = (i + .5f * row) * (360f / count);
                    float angle = yaw * Mathf.Deg2Rad;
                    string gold = row == 0 ? Mango : (i % 2 == 0 ? "FFE462" : "FFCA27");
                    Part.Put(parent, "cone", gold, radius * Mathf.Sin(angle), height,
                        radius * Mathf.Cos(angle), .49f, .53f, .49f, tilt, yaw);
                }
            }
            Part.Put(parent, "cone", "FFF08A", 0, .79f, 0, .51f, .55f, .51f);
            Part.Put(parent, "cone", Mango, 0, -.79f, 0, .51f, .55f, .51f, 180);
        }

        private static void ConchCake(Transform parent)
        {
            Part.Put(parent, "ball", "FFE2A0", 0, -.07f, 0, 1.66f, 1.58f, 1.52f);
            Part.Put(parent, "ball", "C25436", 0, -.72f, 0, 1.38f, .42f, 1.25f);
            Part.Put(parent, "ring", "FF8574", 0, -.60f, 0, 1.53f, .20f, 1.42f);
            Part.Put(parent, "ball", Cream, 0, .43f, 0, 1.48f, .51f, 1.38f);

            // Pipe a widening guava swirl along the curved front of the shell.
            for (int i = 0; i < 15; i++)
            {
                float angle = i * 34f - 85f;
                float radius = .04f + i * .043f;
                float x = radius * Mathf.Cos(angle * Mathf.Deg2Rad);
                float y = radius * Mathf.Sin(angle * Mathf.Deg2Rad);
                float z = -.76f * Mathf.Sqrt(1f - radius * radius / .64f);
                float tangent = angle - Mathf.Atan2(.072f, radius) * Mathf.Rad2Deg;
                Part.Put(parent, "ball", Coral, x, y - .07f, z,
                    .11f + radius * .19f, .17f + radius * .76f, .18f, 0, 0, tangent);
            }

            Part.Put(parent, "ring", Mango, 0, .66f, 0, .89f, .21f, .89f);
            Part.Put(parent, "cone", "FFD746", 0, .85f, 0, .44f, .55f, .44f);
            Part.Put(parent, "cone", Mango, -.32f, .80f, 0, .35f, .46f, .35f, 0, 0, 26);
            Part.Put(parent, "cone", Mango, .32f, .80f, 0, .35f, .46f, .35f, 0, 0, -26);
            Part.Put(parent, "gem", "14D8CD", 0, .70f, -.41f, .24f, .30f, .18f);
        }
    }
}
