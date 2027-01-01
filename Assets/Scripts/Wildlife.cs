using UnityEngine;
using UnityEngine.Rendering;

namespace Brinebell
{
    public sealed class Wildlife
    {
        const string Ink = "152450", Cream = "FFF4C6", Gold = "FFB638", Mint = "66FFDB";
        // X follows the current. Y and Z stagger the swimmers, W sets their size.
        static readonly Vector4[] formation = {
            new Vector4(2.55f, .24f, 0, 1.06f),
            new Vector4(1.25f, -.54f, .42f, .84f),
            new Vector4(.85f, .93f, -.38f, .96f),
            new Vector4(.03f, .03f, .14f, .87f),
            new Vector4(-.68f, -1.03f, -.43f, .77f),
            new Vector4(-1.17f, .67f, .39f, .91f),
            new Vector4(-1.84f, -.36f, -.23f, 1),
            new Vector4(-2.91f, .48f, .16f, .73f)
        };
        // Flight lanes clear each realm's scenery: orbit radius, height and size.
        static readonly Vector3[] lanes = {
            new Vector3(22.5f, 14.45f, 1), new Vector3(20.9f, 17.5f, .9f), new Vector3(21.8f, 13.6f, .74f)
        };

        readonly int stage;
        Transform flock;
        readonly Rig[] schools = new Rig[4];
        readonly Rig[] visitors = new Rig[2];
        readonly Mesh schoolMesh, visitorMesh;
        Material glaze;

        public Wildlife(Transform root, int stage)
        {
            this.stage = stage;
            flock = Child(root, "Wildlife");
            schoolMesh = Batch("Shoal", formation.Length,
                Part.Sculpt("Minnow", Fish), Part.Sculpt("Fork", Fork));
            visitorMesh = Batch(stage == 0 ? "Mosaic turtle" : stage == 1 ? "Cloud whale" : "Star moth", 1,
                Part.Sculpt("Body", Body), Part.Sculpt("Tail", Tail),
                Part.Sculpt("Port", p => Wing(p, -1)), Part.Sculpt("Starboard", p => Wing(p, 1)));

            for (int i = 0; i < schools.Length; i++)
                schools[i] = new Rig(flock, schoolMesh, glaze, false);
            for (int i = 0; i < visitors.Length; i++)
            {
                visitors[i] = new Rig(flock, visitorMesh, glaze, true);
                visitors[i].bones[0].localScale = Vector3.one * ((i == 0 ? 2.65f : 2.1f) * lanes[stage].z);
            }
            Animate(0);
        }

        static Transform Child(Transform parent, string name)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            return child;
        }

        // Each sculpture is authored about its hinge. One rigid bone per section lets
        // an entire shoal draw in one pass, with no vertex uploads from the game loop.
        static Mesh Batch(string name, int copies, params Mesh[] pieces)
        {
            var vertices = new System.Collections.Generic.List<Vector3>();
            var normals = new System.Collections.Generic.List<Vector3>();
            var colors = new System.Collections.Generic.List<Color>();
            var triangles = new System.Collections.Generic.List<int>();
            var weights = new System.Collections.Generic.List<BoneWeight>();
            var poses = new Matrix4x4[copies * pieces.Length];
            for (int i = 0; i < poses.Length; i++)
            {
                var piece = pieces[i % pieces.Length];
                int start = vertices.Count;
                vertices.AddRange(piece.vertices);
                normals.AddRange(piece.normals);
                colors.AddRange(piece.colors);
                foreach (int index in piece.triangles) triangles.Add(start + index);
                poses[i] = Matrix4x4.identity;
                for (int v = start; v < vertices.Count; v++)
                    weights.Add(new BoneWeight { boneIndex0 = i, weight0 = 1 });
            }
            var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.bindposes = poses;
            mesh.boneWeights = weights.ToArray();
            foreach (var piece in pieces) Object.Destroy(piece);
            return mesh;
        }

        sealed class Rig
        {
            public readonly Transform root;
            public readonly Transform[] bones;

            public Rig(Transform parent, Mesh mesh, Material material, bool visitor)
            {
                root = Child(parent, mesh.name);
                bones = new Transform[visitor ? 4 : formation.Length * 2];
                for (int i = 0; i < (visitor ? 1 : formation.Length); i++)
                {
                    var body = bones[2*i] = Child(root, "Body");
                    var tail = bones[2*i+1] = Child(body, "Tail");
                    tail.localPosition = Vector3.left * (visitor ? .51f : .43f);
                    if (!visitor) body.localScale = Vector3.one * formation[i].w;
                }
                if (visitor)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        var wing = bones[i+2] = Child(bones[0], "Wing");
                        wing.localPosition = new Vector3(.14f, 0, (2*i-1)*.19f);
                    }
                }
                var skin = root.gameObject.AddComponent<SkinnedMeshRenderer>();
                skin.sharedMaterial = material;
                skin.sharedMesh = mesh;
                skin.rootBone = root;
                skin.bones = bones;
                skin.quality = SkinQuality.Bone1;
                skin.shadowCastingMode = ShadowCastingMode.Off;
                skin.receiveShadows = false;
                // Include the whole moving formation even when the lead fish is offscreen.
                skin.localBounds = new Bounds(Vector3.zero, visitor ? Vector3.one * 9 : new Vector3(9, 5, 4));
            }
        }

        public void Animate(float elapsed)
        {
            if (!flock) return;
            for (int i = 0; i < schools.Length; i++) Swim(schools[i], i, elapsed);
            for (int i = 0; i < visitors.Length; i++) Glide(visitors[i], i, elapsed);
        }

        // Counter-rotating currents outside the swimmer's 18-unit play area.
        static void Orbit(Transform root, float angle, float radius, float height, int direction)
        {
            root.localPosition = new Vector3(radius * Mathf.Sin(angle), height, radius * Mathf.Cos(angle));
            root.localRotation = Quaternion.Euler(0, angle * Mathf.Rad2Deg + (direction < 0 ? 180 : 0), 0);
        }

        void Swim(Rig rig, int index, float t)
        {
            int direction = index < 2 ? 1 : -1;
            float phase = t * .83f + index * 1.8f;
            float speed = (index < 2 ? .143f : .114f) + stage * .012f;
            float angle = (index < 2 ? -1.24f : .83f) + (index % 2) * Mathf.PI
                + direction * (speed * t + .046f * Mathf.Sin(phase));
            float height = (index < 2 ? 6.2f : 10.45f) + .76f * Mathf.Sin(phase * .61f);
            Orbit(rig.root, angle, index < 2 ? 20.1f : 20.8f, height, direction);
            for (int i = 0; i < formation.Length; i++)
            {
                var slot = formation[i];
                var body = rig.bones[2*i];
                float ripple = phase * 1.7f - i * .83f;
                float beat = t * (8 + stage + .27f*i) + index + i * 2.4f;
                body.localPosition = new Vector3(slot.x + .18f * Mathf.Sin(ripple),
                    slot.y + .21f * Mathf.Sin(ripple + .8f), slot.z + .21f * Mathf.Cos(ripple));
                body.localRotation = Quaternion.Euler(8 * Mathf.Sin(ripple),
                    direction * slot.x * 2.8f + 6 * Mathf.Sin(beat), 9 * Mathf.Cos(ripple + .8f));
                rig.bones[2*i+1].localRotation = Quaternion.Euler(0, 34 * Mathf.Cos(beat), 0);
            }
        }

        void Glide(Rig rig, int index, float t)
        {
            float wave = t * .56f + index * 2.5f;
            float beat = t * (stage == 0 ? 1.76f : stage == 1 ? 1.25f : 3.32f) + index * 2;
            float stroke = Mathf.Sin(beat);
            Orbit(rig.root, -.65f + index * Mathf.PI + t * (.062f + stage * .009f),
                lanes[stage].x + .46f * Mathf.Sin(wave),
                lanes[stage].y + 1.24f * Mathf.Sin(wave) - .24f * stroke, 1);
            var body = rig.bones[0];
            body.localRotation = Quaternion.Euler(14 * Mathf.Cos(wave), 5 * stroke, 11 * Mathf.Cos(wave));
            rig.bones[1].localRotation = Quaternion.Euler(0, 14 * Mathf.Cos(beat),
                (stage == 1 ? 28 : 11) * stroke);
            float lift = stage == 2 ? 12 + 47 * stroke : -12 + 26 * stroke;
            for (int i = 0; i < 2; i++)
            {
                int side = 2*i - 1;
                rig.bones[i+2].localRotation = Quaternion.Euler(-side * lift,
                    side * 12 * Mathf.Cos(beat), 0);
            }
        }

        public void Clear()
        {
            if (flock)
            {
                flock.gameObject.SetActive(false);
                Object.Destroy(flock.gameObject);
                flock = null;
            }
            Object.Destroy(schoolMesh);
            Object.Destroy(visitorMesh);
        }

        void Fish(Transform p)
        {
            string color = stage == 0 ? "FF692C" : stage == 1 ? "FFF2CD" : "7652EA";
            var body = Part.Put(p, "drop", color, -.07f, 0, 0, .5f, 1.05f, .35f, 0, 0, 90);
            glaze = body.GetComponent<MeshRenderer>().sharedMaterial;
            if (stage == 0)
            {
                Part.Put(p, "ball", Cream, .06f, 0, 0, .19f, .53f, .38f, 0, 0, -12);
                Part.Put(p, "gem", Gold, -.08f, .23f, 0, .29f, .35f, .1f, 0, 0, 32);
                Part.Put(p, "gem", "C83944", -.12f, -.03f, 0, .24f, .15f, .59f, 0, 0, 22);
            }
            else if (stage == 1)
            {
                Part.Put(p, "ball", "EF4436", .22f, .15f, 0, .37f, .2f, .27f);
                Part.Put(p, "gem", Gold, -.12f, .2f, 0, .21f, .62f, .08f, 0, 0, 49);
                Part.Put(p, "gem", "15BEBD", -.12f, -.04f, 0, .39f, .12f, 1.1f);
            }
            else
            {
                Part.Put(p, "gem", Mint, -.09f, -.03f, 0, .64f, .16f, .47f);
                Part.Put(p, "gem", "FF6BD9", .18f, .27f, 0, .07f, .36f, .07f, 0, 0, -35);
                Part.Put(p, "ball", Mint, .28f, .42f, 0, .17f, .17f, .17f);
            }
            for (int s = -1; s <= 1; s += 2)
                Part.Put(p, "ball", Ink, .268f, .033f, s*.147f, .115f, .14f, .065f);
        }

        void Fork(Transform p)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                if (stage == 0)
                    Part.Put(p, "drop", Gold, -.16f, s*.094f, 0, .2f, .49f, .1f, 0, 0, 90-s*32);
                else if (stage == 1)
                    Part.Put(p, "drop", "F45338", -.28f, s*.105f, 0, .15f, .77f, .07f, 0, 0, 90-s*21);
                else
                    Part.Put(p, "gem", s == 1 ? Mint : "FF6BD9", -.23f, s*.076f, 0, .15f, .64f, .09f, 0, 0, 90-s*19);
            }
        }

        void Body(Transform p)
        {
            if (stage == 0)
            {
                Part.Put(p, "ball", Cream, 0, -.09f, 0, 1.1f, .39f, .93f);
                Part.Put(p, "ball", Gold, 0, 0, 0, 1.19f, .18f, 1.04f);
                Part.Put(p, "ball", "117D87", 0, .08f, 0, 1.14f, .62f, .97f);
                Part.Put(p, "ball", "42D9A6", .6f, .03f, 0, .55f, .43f, .45f);
                Part.Put(p, "ball", Cream, .65f, -.059f, 0, .47f, .26f, .411f);
                for (int i = -1; i <= 1; i++)
                    Part.Put(p, "gem", Mint, i*.3f, .38f-i*i*.06f, 0, .31f, .13f, .4f, 0, 0, -i*22);
            }
            else if (stage == 1)
            {
                Part.Put(p, "drop", "3289C4", 0, 0, 0, .94f, 1.69f, .84f, 0, 0, 90);
                Part.Put(p, "drop", Cream, 0, -.14f, 0, .73f, 1.63f, .81f, 0, 0, 94);
                Part.Put(p, "cone", Gold, .78f, .39f, 0, .17f, .59f, .17f, 0, 0, -46);
                for (int i = -1; i <= 1; i++)
                    Part.Put(p, "ball", "E2FAFF", .11f+i*.23f, .44f-i*i*.115f, 0, .42f, .4f, .44f);
            }
            else
            {
                Part.Put(p, "drop", "5147BC", 0, 0, 0, .48f, 1.24f, .44f, 0, 0, 90);
                Part.Put(p, "ball", Mint, .42f, .07f, 0, .49f, .47f, .48f);
                Part.Put(p, "ring", Gold, .14f, 0, 0, .65f, .09f, .65f, 0, 0, 90);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                float x = stage == 0 ? .704f : stage == 1 ? .54f : .5f;
                float z = s * (stage == 0 ? .191f : stage == 1 ? .355f : .21f);
                Part.Put(p, "ball", Ink, x, .062f, z, .118f, .148f, .09f);
                Part.Put(p, "ball", "FFFFFF", x+.017f, .091f, z+s*.038f, .04f, .04f, .03f);
                if (stage == 0)
                    for (int i = -1; i <= 1; i++)
                        Part.Put(p, "ball", "3BE3A2", i*.27f, .21f, s*(.409f-i*i*.061f), .21f, .22f, .14f);
                else if (stage == 1)
                    Part.Put(p, "ball", "FF9A86", x-.1f, -.038f, s*.39f, .18f, .07f, .045f);
                else
                {
                    Part.Put(p, "ball", Gold, .53f, .36f, s*.18f, .04f, .48f, .04f, s*22, 0, -24);
                    Part.Put(p, "gem", "FF8BDD", .62f, .56f, s*.264f, .145f, .24f, .145f);
                }
            }
        }

        void Tail(Transform p)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                if (stage == 0)
                    Part.Put(p, "drop", "31C9A1", -.025f, -.1f, s*.34f, .12f, .63f, .25f, 0, s*38, 90);
                else if (stage == 1)
                    Part.Put(p, "drop", "1BBEBE", -.29f, .04f, s*.2f, .16f, .79f, .28f, 0, s*48, 78);
                else
                    Part.Put(p, "drop", "F673C1", -.36f, -.04f, s*.11f, .14f, .98f, .11f, 0, s*19, 95);
            }
        }

        void Wing(Transform p, int s)
        {
            if (stage == 0)
            {
                Part.Put(p, "drop", "42D9A6", -.09f, -.06f, s*.44f, .12f, 1.18f, .36f, 0, s*64, 90);
                Part.Put(p, "ball", Mint, -.16f, -.06f, s*.67f, .22f, .131f, .14f);
            }
            else if (stage == 1)
            {
                Part.Put(p, "drop", "159CB3", -.24f, -.06f, s*.42f, .19f, 1.16f, .31f, 0, s*55, 90);
                Part.Put(p, "drop", Cream, -.09f, -.06f, s*.43f, .145f, .92f, .22f, 0, s*70, 90);
            }
            else
            {
                Part.Put(p, "drop", "A05DF1", -.1f, 0, s*.56f, .11f, 1.57f, .79f, 0, s*94, 90);
                Part.Put(p, "drop", "F778D3", -.46f, -.03f, s*.39f, .12f, 1.21f, .48f, 0, s*49, 90);
                Part.Put(p, "ball", Ink, -.065f, 0, s*.79f, .48f, .14f, .48f);
                Part.Put(p, "gem", Mint, -.065f, 0, s*.79f, .36f, .24f, .43f);
                Part.Put(p, "gem", Gold, -.47f, -.03f, s*.39f, .23f, .18f, .31f);
            }
        }
    }
}
