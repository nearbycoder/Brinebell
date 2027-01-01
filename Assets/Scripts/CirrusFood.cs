using UnityEngine;

namespace Brinebell
{
    public static class CirrusFood
    {
        public static void Build(Transform parent, int kind)
        {
            switch (kind)
            {
                case 0: CloudPlum(parent); break;
                case 1: KiteMelon(parent); break;
                case 2: GardenTart(parent); break;
                case 3: BellPalace(parent); break;
            }
        }

        private static void CloudPlum(Transform p)
        {
            Part.Put(p, "ball", "853DB5", 0, 0.01f, 0, 1.57f, 1.61f, 1.54f);
            Part.Put(p, "ball", "C353C7", -0.26f, 0.19f, -0.20f, 1.09f, 1.23f, 1.23f, rz: 15);
            Part.Put(p, "ball", "EE76BB", 0.27f, 0.21f, -0.21f, 1.04f, 1.18f, 1.18f, rz: -12);
            Part.Put(p, "ball", "FFF5DB", -0.40f, 0.50f, -0.70f, 0.13f, 0.24f, 0.07f, 20, 0, -35);
            Part.Put(p, "ball", "FFCEE3", -0.24f, 0.59f, -0.67f, 0.09f, 0.09f, 0.07f);

            // A bank of whipped cream wraps around the lower half.
            Part.Put(p, "ball", "ABC7F9", 0, -0.53f, 0, 1.32f, 0.76f, 1.34f);
            Part.Put(p, "ball", "EDFCFF", -0.58f, -0.20f, -0.24f, 0.80f, 0.70f, 0.75f);
            Part.Put(p, "ball", "FFF8EF", -0.28f, -0.36f, -0.56f, 0.75f, 0.70f, 0.68f);
            Part.Put(p, "ball", "D0E9FF", 0.14f, -0.43f, -0.58f, 0.62f, 0.55f, 0.56f);
            Part.Put(p, "ball", "FFFAEB", 0.54f, -0.33f, -0.39f, 0.76f, 0.72f, 0.74f);
            Part.Put(p, "ball", "D5F7FF", 0.66f, -0.20f, 0.13f, 0.68f, 0.58f, 0.69f);
            Part.Put(p, "ball", "FFFAEB", 0.31f, -0.22f, 0.58f, 0.83f, 0.78f, 0.70f);
            Part.Put(p, "ball", "C5E7FF", -0.38f, -0.32f, 0.50f, 0.92f, 0.76f, 0.78f);

            Part.Put(p, "drum", "51345B", 0.015f, 0.80f, 0, 0.11f, 0.43f, 0.11f, rz: -19);
            Part.Put(p, "drop", "0E9F90", -0.24f, 0.87f, 0, 0.31f, 0.73f, 0.34f, rz: 69);
            Part.Put(p, "drop", "76EDAD", 0.28f, 0.85f, -0.11f, 0.26f, 0.61f, 0.32f, rz: -58);
        }

        private static void KiteMelon(Transform p)
        {
            Part.Put(p, "ball", "EC5026", 0, 0, 0, 1.45f, 1.62f, 1.47f);
            Part.Put(p, "ball", "FFA32B", 0, 0, -0.40f, 0.59f, 1.55f, 0.85f);
            Part.Put(p, "ball", "FF8D23", 0, 0, 0.39f, 0.62f, 1.55f, 0.88f);
            for (int side = -1; side <= 1; side += 2)
            {
                Part.Put(p, "ball", "FF7721", side * 0.38f, 0, -0.30f, 0.56f, 1.49f, 0.77f);
                Part.Put(p, "ball", "FF9420", side * 0.38f, 0, 0.30f, 0.56f, 1.49f, 0.77f);

                // Swept pinions with a contrasting leading edge.
                Part.Put(p, "drop", "087F91", side * 0.80f, 0.34f, 0, 0.39f, 1.05f, 0.40f, rz: side * -38);
                Part.Put(p, "drop", "63EED6", side * 0.82f, 0.34f, -0.10f, 0.29f, 0.90f, 0.35f, rz: side * -38);
                Part.Put(p, "drop", "FFF0AE", side * 0.85f, 0.10f, -0.12f, 0.28f, 0.68f, 0.35f, rz: side * -62);
                Part.Put(p, "drop", "FFC541", side * 0.81f, -0.10f, -0.10f, 0.23f, 0.52f, 0.30f, rz: side * -83);

                Part.Put(p, "drop", "FFF4B7", side * 0.36f, 0.18f, -0.67f, 0.10f, 0.19f, 0.08f, rz: side * -16);
                Part.Put(p, "drop", "FFF4B7", side * 0.35f, -0.09f, -0.68f, 0.08f, 0.14f, 0.07f, rz: side * -16);
            }
            Part.Put(p, "drum", "177668", -0.04f, 0.83f, 0, 0.13f, 0.30f, 0.13f, rz: 21);
            Part.Put(p, "drop", "92E345", 0.16f, 0.83f, -0.04f, 0.21f, 0.58f, 0.32f, rz: -62);
            Part.Put(p, "gem", "F23E34", 0, -0.86f, 0, 0.36f, 0.43f, 0.35f);
        }

        private static void GardenTart(Transform p)
        {
            Part.Put(p, "stone", "974B45", 0, -0.18f, 0, 1.64f, 1.50f, 1.62f);
            Part.Put(p, "stone", "623853", -0.08f, -0.64f, 0.03f, 0.98f, 0.76f, 0.95f);
            Part.Put(p, "drum", "E98835", 0, -0.09f, 0, 1.77f, 0.47f, 1.77f);
            Part.Put(p, "drum", "FFDB86", 0, 0.13f, 0, 1.80f, 0.16f, 1.80f);
            Part.Put(p, "drum", "E33B4C", 0, 0.24f, 0, 1.82f, 0.13f, 1.82f);
            Part.Put(p, "ring", "FFB944", 0, 0.32f, 0, 1.96f, 0.21f, 1.96f);
            Part.Put(p, "ball", "8DD94A", 0, 0.37f, 0, 1.68f, 0.46f, 1.68f);

            // Raspberry filling spills over the crust.
            Part.Put(p, "ball", "E33B4C", -0.42f, 0.12f, -0.78f, 0.18f, 0.34f, 0.15f);
            Part.Put(p, "ball", "E33B4C", 0.19f, 0.05f, -0.86f, 0.22f, 0.48f, 0.19f);
            Part.Put(p, "ball", "E33B4C", 0.40f, 0.15f, -0.79f, 0.12f, 0.25f, 0.12f);

            Part.Put(p, "drum", "87403C", -0.31f, 0.68f, 0.07f, 0.14f, 0.41f, 0.14f, rz: 8);
            Part.Put(p, "stone", "0DA785", -0.34f, 0.89f, 0.07f, 0.59f, 0.51f, 0.59f);
            Part.Put(p, "ball", "FF5341", -0.48f, 0.85f, -0.15f, 0.16f, 0.16f, 0.16f);
            Part.Put(p, "ball", "FFC43D", -0.25f, 0.96f, -0.18f, 0.13f, 0.13f, 0.13f);
            Part.Put(p, "drum", "87403C", 0.30f, 0.64f, -0.08f, 0.11f, 0.32f, 0.11f);
            Part.Put(p, "drop", "167464", 0.30f, 0.81f, -0.08f, 0.42f, 0.55f, 0.42f);
            Part.Put(p, "ball", "FA4930", 0.30f, 0.78f, -0.26f, 0.14f, 0.14f, 0.14f);
            Part.Put(p, "ball", "FFF0A9", -0.06f, 0.54f, -0.53f, 0.20f, 0.18f, 0.20f);
            Part.Put(p, "ball", "FF6840", 0.10f, 0.51f, -0.59f, 0.16f, 0.16f, 0.16f);
        }

        private static void BellPalace(Transform p)
        {
            Part.Put(p, "ball", "FFB126", 0, -0.08f, 0, 1.56f, 1.53f, 1.56f);
            Part.Put(p, "drum", "DB6422", 0, -0.44f, 0, 1.52f, 0.32f, 1.52f);
            Part.Put(p, "ring", "FFDF62", 0, -0.56f, 0, 1.88f, 0.22f, 1.88f);
            Part.Put(p, "ball", "F04924", 0, -0.83f, 0, 0.43f, 0.43f, 0.43f);

            // Recessed arch and a jewel on the front of the bell.
            Part.Put(p, "box", "2A2556", 0, -0.23f, -0.75f, 0.50f, 0.49f, 0.16f);
            Part.Put(p, "drum", "2A2556", 0, 0.01f, -0.75f, 0.50f, 0.16f, 0.50f, rx: 90);
            Part.Put(p, "ring", "FFE991", 0, 0.01f, -0.80f, 0.66f, 0.14f, 0.66f, rx: 90);
            Part.Put(p, "gem", "49F4DF", 0, 0.01f, -0.86f, 0.28f, 0.38f, 0.23f);

            for (int side = -1; side <= 1; side += 2)
            {
                Part.Put(p, "drum", "FFE991", side * 0.28f, -0.23f, -0.79f, 0.11f, 0.52f, 0.11f);
                Part.Put(p, "drum", "D94B29", side * 0.75f, -0.06f, 0, 0.32f, 0.85f, 0.32f);
                Part.Put(p, "ring", "FFCC37", side * 0.75f, 0.26f, 0, 0.53f, 0.12f, 0.53f);
                Part.Put(p, "cone", "FFDB43", side * 0.75f, 0.47f, 0, 0.51f, 0.45f, 0.51f);
                Part.Put(p, "ball", "FF6741", side * 0.75f, 0.69f, 0, 0.15f, 0.15f, 0.15f);
            }

            Part.Put(p, "drum", "08797C", 0, 0.38f, 0, 1.42f, 0.17f, 1.42f);
            Part.Put(p, "ring", "FFF093", 0, 0.46f, 0, 1.62f, 0.13f, 1.62f);
            Part.Put(p, "cone", "F98B1C", 0, 0.65f, 0, 1.52f, 0.39f, 1.52f);
            Part.Put(p, "ring", "FFDC43", 0, 0.69f, 0, 0.83f, 0.10f, 0.83f);
            Part.Put(p, "drop", "FFE260", 0, 0.87f, 0, 0.40f, 0.52f, 0.40f);
            Part.Put(p, "gem", "16BFAB", 0, 1.06f, 0, 0.17f, 0.22f, 0.17f);
        }
    }
}
