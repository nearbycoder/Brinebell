using UnityEngine;

namespace Brinebell
{
    // Keep one shared sculpture per species. Bite positions are local to each serving.
    public sealed class Feast
    {
        static readonly float[] radii = { .74f, 1.15f, 1.86f, 3.85f };
        static readonly Vector3[] shoal = {
            new Vector3(0,4,-9.6f), new Vector3(-3,3,-9), new Vector3(3,4.7f,-8),
            new Vector3(-4,5,-5), new Vector3(4.5f,2,-4), new Vector3(0,2,-3),
            new Vector3(-9,6,0), new Vector3(9,4,2),
            new Vector3(-1,4.8f,-4), new Vector3(3,6,0), new Vector3(-6,3,1),
            new Vector3(8,7,-4), new Vector3(-10,8,5), new Vector3(10,3,7),
            new Vector3(-2,3,3), new Vector3(6,5,6), new Vector3(-6,7,7),
            new Vector3(0,9,0), new Vector3(0,6,12)
        };
        readonly Mesh[] models = new Mesh[4];
        readonly Serving[] meals = new Serving[Voyage.Count];
        readonly Vector4[] shadows = new Vector4[Voyage.Count];
        Mesh landscape;
        Mesh beaconMesh;
        public Transform Beacon { get; private set; }
        GameObject root;

        public sealed class Serving
        {
            public int Slot;
            public Transform Body;
            public MeshRenderer Skin;
            public int Hp;
            public int Max;
            public float Distance;
            public int Kind => Voyage.Kind(Slot);
            public float Radius => Body.localScale.x;
            readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
            readonly Vector4[] cuts = new Vector4[12];
            int cutCount;
            float flash;

            public bool Chomp(Vector3 contact, int power)
            {
                Hp = Mathf.Max(0, Hp - power);
                if (Hp == 0)
                {
                    Body.gameObject.SetActive(false);
                    return true;
                }
                flash = .3f;
                Vector3 local = Body.InverseTransformPoint(contact);
                float size = Mathf.Clamp(Mathf.Sqrt((float)power / Max) * .97f, .21f, .68f);
                // Repeated bites in the same spot widen the existing cavity.
                for (int i = 0; i < cutCount; i++)
                {
                    Vector3 center = cuts[i];
                    if ((local-center).sqrMagnitude > cuts[i].w) continue;
                    cuts[i].w += size * size;
                    return false;
                }
                int index = Mathf.Min(cutCount, cuts.Length - 1);
                cuts[index] = new Vector4(local.x, local.y, local.z, size * size);
                cutCount = index + 1;
                return false;
            }

            public void Animate(Voyage run)
            {
                if (Hp == 0) return;
                float t = run.elapsed;
                float wave = t * 1.4f + Slot * 1.67f;
                Vector3 location = shoal[Slot];
                float angle = run.stage * 71;
                if (Kind == 3)
                {
                    angle += run.Phase * 95 + Mathf.Sin(t*.47f) * (6+run.Route*1.4f);
                    location.y += (1+run.stage)*Mathf.Sin(.73f*t);
                }
                else if (run.leg == 1)
                {
                    angle += 115 + Mathf.Sin(t*.38f+Kind)*22;
                    location.y = 6.5f + 3.7f*Mathf.Sin(Slot*1.95f+t*.46f);
                }
                else if (run.leg == 2)
                {
                    angle += 218 + (Kind == 1 ? -1 : 1) * t * (5+run.stage*2);
                    location.y += 1.5f*Mathf.Sin(wave*.6f);
                }
                Body.localPosition = Quaternion.Euler(0,angle,0)*location + Vector3.up*(.18f*Mathf.Sin(wave));
                Body.localRotation = Quaternion.Euler(0, Mathf.Sin(wave * .45f) * 17, Mathf.Cos(wave) * 4);
                float fraction = (float)Hp / Max;
                float radius = radii[Kind] * (.46f + .54f * Mathf.Sqrt(fraction));
                Body.localScale = Vector3.one * radius * (1 - flash * .28f);
                flash = Mathf.Max(0, flash - Time.deltaTime * 2);
            }

            public void Light(bool selected, bool edible)
            {
                block.SetFloat("_Glow", flash + (selected ? .24f : 0));
                block.SetColor("_Tint", edible ? Color.white : new Color(.67f,.69f,.86f));
                block.SetFloat("_CutCount", cutCount);
                if (cutCount > 0) block.SetVectorArray("_Cuts", cuts);
                Skin.SetPropertyBlock(block);
            }
        }

        Wildlife wildlife;
        public void Build(Voyage run)
        {
            Clear();
            root = new GameObject(Voyage.Realms[run.stage]);
            wildlife = new Wildlife(root.transform, run.stage);
            switch (run.stage)
            {
                case 0: landscape = Part.Sculpt(root.name, Lagoon.Build); break;
                case 1: landscape = Part.Sculpt(root.name, Cirrus.Build); break;
                default: landscape = Part.Sculpt(root.name, Orbit.Build); break;
            }
            Part.Display(root, landscape);
            beaconMesh = Part.Sculpt("Tide ring", Guardians.Beacon);
            Beacon = new GameObject("Tide ring").transform;
            Beacon.SetParent(root.transform,false);
            Part.Display(Beacon.gameObject,beaconMesh);
            Beacon.gameObject.SetActive(false);
            for (int k = 0; k < models.Length; k++)
            {
                int kind = k;
                models[k] = Part.Sculpt(run.Meal(k), parent => {
                    if (kind == 3) Guardians.Build(parent,run.Route);
                    else if (run.stage == 0) LagoonFood.Build(parent, kind);
                    else if (run.stage == 1) CirrusFood.Build(parent, kind);
                    else OrbitFood.Build(parent, kind);
                });
            }
            for (int i = 0; i < meals.Length; i++)
            {
                if (run.Gone(i)) continue;
                int kind = Voyage.Kind(i);
                var body = new GameObject(models[kind].name);
                body.transform.SetParent(root.transform, false);
                meals[i] = new Serving { Slot = i, Body = body.transform,
                    Skin = Part.Display(body, models[kind]), Hp = run.Health(kind), Max = run.Health(kind) };
                if (kind == 3) meals[i].Hp -= run.bossDamage;
                meals[i].Animate(run);
            }
        }

        public void Clear()
        {
            wildlife?.Clear();
            wildlife = null;
            if (root) root.SetActive(false);
            Object.Destroy(root);
            Object.Destroy(landscape);
            Object.Destroy(beaconMesh);
            foreach (var model in models) Object.Destroy(model);
            System.Array.Clear(meals, 0, meals.Length);
            System.Array.Clear(shadows,0,shadows.Length);
            Shader.SetGlobalVectorArray("_Shadows",shadows);
        }

        public Serving Aim(Transform eye, Voyage run, out Serving guide, bool findLeftovers = false)
        {
            Serving target = null;
            guide = null;
            float best = float.PositiveInfinity;
            foreach (Serving meal in meals)
            {
                if (meal == null || meal.Hp == 0) continue;
                meal.Animate(run);
                Vector3 pos = meal.Body.position;
                float spread = meal.Radius + pos.y*.14f;
                shadows[meal.Slot] = new Vector4(pos.x,pos.z,1/(spread*spread),.82f);
                if (meal.Kind == 3) meal.Body.LookAt(2*meal.Body.position-eye.position);
                Vector3 delta = meal.Body.position - eye.position;
                float depth = Vector3.Dot(delta, eye.forward);
                float radius = meal.Radius * .85f;
                float chord = radius * radius - (delta.sqrMagnitude - depth * depth);
                if (depth > 0 && chord >= 0)
                {
                    meal.Distance = Mathf.Max(.1f, depth - Mathf.Sqrt(chord));
                    if (target == null || meal.Distance < target.Distance) target = meal;
                }
                if (!run.Ready(meal.Kind)) continue;
                float cost = delta.magnitude;
                if (meal.Kind == 3) cost += findLeftovers ? 100 : -100;
                if ((run.flavors & (1<<meal.Kind)) == 0) cost -= 40;
                if (cost < best) { best = cost; guide = meal; }
            }
            foreach (Serving meal in meals)
                if (meal != null && meal.Hp > 0) meal.Light(meal == target, run.Ready(meal.Kind) && !(meal.Kind==3 && run.Shielded));
            for (int i=0;i<meals.Length;i++)
                if (meals[i] != null && meals[i].Hp == 0) shadows[i] = Vector4.zero;
            Shader.SetGlobalVectorArray("_Shadows",shadows);
            return target;
        }

        public bool UpdateRing(Transform eye, Voyage run)
        {
            wildlife?.Animate(run.elapsed);
            Beacon.gameObject.SetActive(run.Shielded);
            if (!run.Shielded) return false;
            float angle = (run.stage*71 + run.Phase*95 - 50) * Mathf.Deg2Rad;
            float height = 5.5f + 2.5f*Mathf.Sin(run.elapsed*.6f + run.Phase);
            Beacon.position = new Vector3(14*Mathf.Sin(angle),height,14*Mathf.Cos(angle));
            Beacon.LookAt(eye);
            Beacon.Rotate(0,0,run.elapsed*35);
            if ((eye.position-Beacon.position).sqrMagnitude > 2.25f) return false;
            Beacon.gameObject.SetActive(false);
            run.BreakSeal();
            return true;
        }

        public void ResolveOverlap(Transform eye)
        {
            foreach (Serving meal in meals)
            {
                if (meal == null || meal.Hp == 0) continue;
                Vector3 delta = eye.position - meal.Body.position;
                float radius = meal.Radius * 1.03f + .1f;
                if (delta.sqrMagnitude < radius * radius)
                    eye.position = meal.Body.position + delta.normalized * radius;
            }
        }
    }
}
