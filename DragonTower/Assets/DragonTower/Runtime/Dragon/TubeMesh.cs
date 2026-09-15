using System.Collections.Generic;
using UnityEngine;

namespace DragonTower
{
    /// Helis boyunca bir halka. Sub: bu halkadan bir sonrakine uzanan dilimin submesh'i.
    public struct TubeRing
    {
        public float P;
        public float Radius;
        public int Sub;

        public TubeRing(float p, float radius, int sub) { P = p; Radius = radius; Sub = sub; }
    }

    /// Her kare yeniden kurulan tüp. Listeler ve Mesh yeniden kullanılır: kare başına tahsis yok.
    public sealed class TubeMesh
    {
        public const int Sides = 10;
        /// Doku bir birimde yarım kez döşenir (2 birim = 1 doku yüksekliği).
        public const float UvPerUnit = 0.5f;

        readonly List<Vector3> verts = new List<Vector3>(8192);
        readonly List<Vector3> normals = new List<Vector3>(8192);
        readonly List<Vector2> uvs = new List<Vector2>(8192);
        readonly List<int>[] tris;

        public Mesh Mesh { get; private set; }

        public TubeMesh(int submeshes)
        {
            Mesh = new Mesh { name = "dragon_tube" };
            tris = new List<int>[submeshes];
            for (int i = 0; i < submeshes; i++) tris[i] = new List<int>(4096);
        }

        public int VertexCount() { return verts.Count; }
        public int TriangleIndexCount(int submesh) { return tris[submesh].Count; }

        public void Build(List<TubeRing> rings)
        {
            verts.Clear();
            normals.Clear();
            uvs.Clear();
            for (int i = 0; i < tris.Length; i++) tris[i].Clear();

            int ringSize = Sides + 1;
            for (int i = 0; i < rings.Count; i++)
            {
                var r = rings[i];
                Vector3 c = HelixGeometry.Point(r.P);
                Vector3 n = HelixGeometry.Outward(r.P);
                Vector3 b = Vector3.Cross(HelixGeometry.Tangent(r.P), n);
                for (int k = 0; k <= Sides; k++)
                {
                    float phi = k * Mathf.PI * 2f / Sides;
                    Vector3 d = n * Mathf.Cos(phi) + b * Mathf.Sin(phi);
                    verts.Add(c + d * r.Radius);
                    normals.Add(d);
                    uvs.Add(new Vector2((float)k / Sides, r.P * UvPerUnit));
                }
            }

            // Sarım: (a, c, b) ve (a, a2, c) → cross dışarı bakar (TubeMeshTests.TrianglesFaceOutward).
            for (int i = 0; i + 1 < rings.Count; i++)
            {
                var list = tris[rings[i].Sub];
                int a0 = i * ringSize, b0 = (i + 1) * ringSize;
                for (int k = 0; k < Sides; k++)
                {
                    int a = a0 + k, a2 = a0 + k + 1, b = b0 + k, c = b0 + k + 1;
                    list.Add(a); list.Add(c); list.Add(b);
                    list.Add(a); list.Add(a2); list.Add(c);
                }
            }

            Mesh.Clear();
            Mesh.SetVertices(verts);
            Mesh.SetNormals(normals);
            Mesh.SetUVs(0, uvs);
            Mesh.subMeshCount = tris.Length;
            for (int i = 0; i < tris.Length; i++) Mesh.SetTriangles(tris[i], i, false);
            Mesh.RecalculateBounds();
        }
    }
}
