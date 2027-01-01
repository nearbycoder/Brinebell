using System;

namespace Brinebell
{
    [Serializable]
    public sealed class Voyage
    {
        public static readonly string[] Realms = { "Citrus Shoals", "The Hanging Sea", "Starwater" };
        public static readonly string[] Routes = {
            "Citrus Shoals", "Kelp Switchbacks", "Honeycomb Reef",
            "The Hanging Sea", "Sugar Jetstream", "Sunset Spires",
            "Starwater", "Gravity Garden", "Lunar Crown"
        };
        public static readonly string[] Guardians = {
            "Mango Puff", "Macaron Crab", "Conch Cake",
            "Cocoa Zeppelin", "Honey Wyvern", "Bell Palace",
            "Prism Ray", "Eclipse Engine", "Bell Moon"
        };
        public const int MaxLevel = 6;
        public static readonly string[] Food = {
            "Citrus Pearl", "Berry Clam", "Sun Urchin", "Conch Cake",
            "Cloud Plum", "Kite Melon", "Garden Tart", "Bell Palace",
            "Comet Drop", "Gas Peach", "Starfruit Sun", "Bell Moon"
        };
        public static readonly string[] Traits = { "Bite force", "Reach", "Swim speed" };
        public static readonly int[] Threshold = { 0, 4, 11, 25 };
        static readonly int[] energy = { 1, 2, 4, 8 };
        static readonly int[] shell = { 2, 4, 7, 12 };
        public const int Count = 19;
        public const int Crown = Count - 1;

        public int stage;
        public int leg;
        public int medals;
        public int bossDamage;
        public int seals;
        public bool chained;
        public int Route => stage * 3 + leg;
        public string Place => Routes[Route];
        public string Meal(int kind) => kind == 3 ? Guardians[Route] : Food[stage*4+kind];
        public int Goal => 25 + leg * 4;
        public int Locks => leg + 1;
        public int Phase => Math.Min(Locks, bossDamage * (Locks+1) / Health(3));
        public bool Shielded => Phase > seals;
        public int Stars
        {
            get
            {
                int total = 0;
                for (int bits = medals; bits > 0; bits >>= 1) total += bits & 1;
                return total;
            }
        }
        public int pearls;
        public int discoveries;
        public int eaten;
        public int[] levels = new int[3];
        public int cleared;
        public float elapsed;
        public float frenzy;
        public float chainTime;
        public int flavors;
        public int Remaining
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Crown; i++) if (!Gone(i)) count++;
                return count;
            }
        }

        public int Mass
        {
            get
            {
                int total = 0;
                for (int i = 0; i < Crown; i++)
                    if (Gone(i)) total += energy[Kind(i)];
                return total;
            }
        }

        public bool Finished => Route == Routes.Length - 1 && Gone(Crown);
        public int Power => (1 + levels[0]) * (frenzy > 0 ? 2 : 1);
        public float Reach => 4.6f + .85f * levels[1] + Math.Min(Goal, Mass) * .075f;
        public float Speed => 5.2f + levels[2] * .85f + (frenzy > 0 ? 2 : 0);
        public float Growth => Math.Min(1f, (float)Mass / Goal);
        static readonly int[] prices = { 6, 14, 24, 36, 50, 68 };
        public int Cost(int trait) => levels[trait] == MaxLevel ? 0 : prices[levels[trait]];
        public bool Gone(int slot) => (cleared & (1 << slot)) != 0;
        public bool Found(int index) => (discoveries & (1 << index)) != 0;
        public static int Kind(int slot) => slot < 8 ? 0 : slot < 14 ? 1 : slot < Crown ? 2 : 3;
        public int Health(int kind) => shell[kind] + (kind == 3 ? Route * 19 : Route * (kind+1));
        public bool Ready(int kind) => kind == 3 ? Finished || (Mass >= Goal && (cleared & (15<<14)) != 0) : Mass >= Threshold[kind];

        public int Strike()
        {
            if (!Ready(3) || Shielded || Gone(Crown)) return 0;
            int stop = (Health(3) * (seals + 1) + Locks) / (Locks + 1);
            int damage = Math.Min(Power, stop - bossDamage);
            bossDamage += damage;
            return damage;
        }

        public void BreakSeal()
        {
            if (!Shielded) return;
            seals++;
            frenzy = Math.Max(frenzy, 3);
        }

        public void Tick(float seconds)
        {
            elapsed += seconds;
            frenzy = Math.Max(0, frenzy - seconds);
            chainTime = Math.Max(0, chainTime - seconds);
            if (chainTime == 0) flavors = 0;
        }

        public bool Buy(int trait)
        {
            if (levels[trait] >= MaxLevel || pearls < Cost(trait)) return false;
            pearls -= Cost(trait);
            levels[trait]++;
            return true;
        }

        public int Swallow(int slot)
        {
            int kind = Kind(slot);
            if (Gone(slot) || !Ready(kind) || (kind == 3 && bossDamage < Health(3))) return 0;
            cleared |= 1 << slot;
            discoveries |= 1 << (stage * 4 + kind);
            eaten++;
            int payout = energy[kind] * (frenzy > 0 ? 2 : 1);
            pearls += payout;
            if (kind < 3)
            {
                flavors |= 1 << kind;
                chainTime = 12;
                if (flavors == 7)
                {
                    frenzy = 10;
                    chained = true;
                    chainTime = 0;
                    flavors = 0;
                }
            }
            else
            {
                int award = 1 | (chained ? 2 : 0) | (cleared == (1 << Count)-1 ? 4 : 0);
                medals |= award << (Route * 3);
            }
            return payout;
        }

        public void Ascend()
        {
            if (Finished || !Gone(Crown)) return;
            if (++leg == 3) { leg = 0; stage++; }
            cleared = flavors = seals = bossDamage = 0;
            chained = false;
            chainTime = frenzy = 0;
        }

        public bool Valid()
        {
            if (stage < 0 || stage > 2 || leg < 0 || leg > 2 || medals < 0 || medals >= 1<<27 ||
                bossDamage < 0 || bossDamage > Health(3) || seals < 0 || seals > Phase || Phase-seals > 1 ||
                (bossDamage > 0 && !Ready(3)) || (bossDamage == Health(3)) != Gone(Crown) ||
                pearls < 0 || eaten < 0 || eaten > Count * Routes.Length || flavors < 0 || flavors > 7 ||
                !(frenzy >= 0 && frenzy <= 10 && chainTime >= 0 && chainTime <= 12) || levels == null || levels.Length != 3 ||
                elapsed < 0 || float.IsNaN(elapsed) || float.IsInfinity(elapsed) ||
                cleared < 0 || cleared >= (1 << Count) || discoveries < 0 || discoveries >= 4096)
                return false;
            foreach (int level in levels) if (level < 0 || level > MaxLevel) return false;
            for (int slot = 0; slot < Count; slot++)
            {
                if (!Gone(slot)) continue;
                int kind = Kind(slot);
                if (!Found(stage * 4 + kind) || !Ready(kind)) return false;
            }
            return !Gone(Crown) || Finished;
        }
    }
}
