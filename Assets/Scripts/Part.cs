using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Brinebell
{
    public static class Part
    {
        static readonly Dictionary<string, Mesh> shapes = new Dictionary<string, Mesh>();
        static readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
        static readonly int pigment = Shader.PropertyToID("_Tint");
        static Material glaze;

        public static void Load()
        {
            glaze = new Material(Resources.Load<Shader>("Glaze"));
            using (var input = new StringReader(Resources.Load<TextAsset>("Sculptures").text))
            {
                string line;
                while ((line = input.ReadLine()) != null)
                {
                    string[] header = line.Split(' ');
                    var points = new Vector3[int.Parse(header[2])];
                    var normals = new Vector3[points.Length];
                    var colors = new Color32[points.Length];
                    var triangles = new int[int.Parse(header[3])];
                    for (int i = 0; i < points.Length; i++)
                    {
                        string[] v = input.ReadLine().Split(' ');
                        points[i] = ReadVector(v, 0);
                        normals[i] = ReadVector(v, 3);
                        colors[i] = Color.white;
                    }
                    for (int i = 0; i < triangles.Length; i += 3)
                    {
                        string[] face = input.ReadLine().Split(' ');
                        for (int j = 0; j < 3; j++)
                            triangles[i+j] = int.Parse(face[j]);
                    }
                    var mesh = new Mesh { name = header[1], vertices = points, normals = normals,
                        colors32 = colors, triangles = triangles };
                    if (mesh.name == "stone") mesh = FlatStone(mesh);
                    shapes.Add(mesh.name, mesh);
                }
            }
        }

        static Mesh FlatStone(Mesh mesh)
        {
            var indices = mesh.triangles;
            var points = mesh.vertices;
            var flat = new Vector3[indices.Length];
            var colors = new Color32[flat.Length];
            for (int i = 0; i < flat.Length; i++)
            {
                flat[i] = points[indices[i]];
                indices[i] = i;
                colors[i] = Color.white;
            }
            mesh.Clear();
            mesh.vertices = flat;
            mesh.colors32 = colors;
            mesh.triangles = indices;
            mesh.RecalculateNormals();
            return mesh;
        }

        static Vector3 ReadVector(string[] fields, int i)
        {
            var locale = CultureInfo.InvariantCulture;
            return new Vector3(float.Parse(fields[i], locale), float.Parse(fields[i+1], locale),
                float.Parse(fields[i+2], locale));
        }

        public static void Unload()
        {
            foreach (var mesh in shapes.Values) Object.Destroy(mesh);
            shapes.Clear();
            Object.Destroy(glaze);
        }

        public static Transform Put(Transform parent, string shape, string rgb,
            float x, float y, float z, float sx, float sy, float sz, float rx=0, float ry=0, float rz=0)
        {
            var part = new GameObject(shape).transform;
            part.SetParent(parent, false);
            part.localPosition = new Vector3(x, y, z);
            part.localRotation = Quaternion.Euler(rx, ry, rz);
            part.localScale = new Vector3(sx, sy, sz);
            Display(part.gameObject, shapes[shape]);
            if (!ColorUtility.TryParseHtmlString("#" + rgb, out Color color))
                throw new ArgumentException("Invalid pigment " + rgb);
            Tint(part, color);
            return part;
        }

        public static MeshRenderer Display(GameObject target, Mesh mesh)
        {
            target.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = target.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = glaze;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return renderer;
        }

        public static void Tint(Transform t, Color color)
        {
            properties.Clear();
            properties.SetColor(pigment, color);
            t.GetComponent<MeshRenderer>().SetPropertyBlock(properties);
        }

        // Bake a palette into vertex colors so each sculpture needs one draw call.
        public static Mesh Sculpt(string name, Action<Transform> build)
        {
            var root = new GameObject(name);
            build(root.transform);
            var parts = root.GetComponentsInChildren<MeshFilter>();
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            var colors = new List<Color32>();
            var points = new List<Vector3>();
            var directions = new List<Vector3>();
            var indices = new List<int>();
            foreach (var part in parts)
            {
                var mesh = part.sharedMesh;
                mesh.GetVertices(points);
                mesh.GetNormals(directions);
                mesh.GetTriangles(indices, 0);
                int offset = vertices.Count;
                foreach (int index in indices) triangles.Add(offset + index);
                var transform = part.transform.localToWorldMatrix;
                var normalMatrix = transform.inverse.transpose;
                part.GetComponent<MeshRenderer>().GetPropertyBlock(properties);
                Color32 color = properties.GetColor(pigment);
                for (int v = 0; v < points.Count; v++)
                {
                    vertices.Add(transform.MultiplyPoint3x4(points[v]));
                    normals.Add(normalMatrix.MultiplyVector(directions[v]).normalized);
                    colors.Add(color);
                }
            }
            var combined = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
            combined.SetVertices(vertices);
            combined.SetNormals(normals);
            combined.SetTriangles(triangles, 0);
            combined.SetColors(colors);
            combined.RecalculateBounds();
            root.SetActive(false);
            Object.Destroy(root);
            return combined;
        }
    }
}
