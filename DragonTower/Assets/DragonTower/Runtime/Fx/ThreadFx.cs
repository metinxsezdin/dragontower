using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DragonTower
{
    /// Sarılan birimden makaraya uçan iplik: yukarı kavisli bezier boyunca kameraya dönük şerit.
    /// Uç 0.19 sn'de makaraya varır, kuyruk arkasından toplanır. ParticleSystem yok: havuzlu mesh.
    public sealed class ThreadFx
    {
        public const int PoolSize = 16;
        public const int Points = 12;
        public const float Duration = 0.3f;
        const float Width = 0.05f;
        const float Arc = 1.2f;

        sealed class Strand
        {
            public GameObject Go;
            public Mesh Mesh;
            public MeshRenderer Renderer;
            public Vector3[] Verts;
            public Vector3[] Normals;
            public Vector3 From, To;
            public float Age;
            public bool Alive;
        }

        readonly List<Strand> strands = new List<Strand>(PoolSize);
        readonly Camera cam;
        int next;

        public ThreadFx(Transform parent, Camera cam)
        {
            this.cam = cam;
            var tris = new int[(Points - 1) * 12];
            for (int i = 0; i < Points - 1; i++)
            {
                int a = i * 2, o = i * 12;
                // İki yüzlü: şerit hangi yöne dönerse dönsün görünür.
                tris[o] = a; tris[o + 1] = a + 2; tris[o + 2] = a + 1;
                tris[o + 3] = a + 1; tris[o + 4] = a + 2; tris[o + 5] = a + 3;
                tris[o + 6] = a; tris[o + 7] = a + 1; tris[o + 8] = a + 2;
                tris[o + 9] = a + 1; tris[o + 10] = a + 3; tris[o + 11] = a + 2;
            }
            for (int i = 0; i < PoolSize; i++)
            {
                var go = Objects.Create("thread_" + i, typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(parent, false);
                var s = new Strand { Go = go, Mesh = new Mesh { name = "thread" }, Verts = new Vector3[Points * 2], Normals = new Vector3[Points * 2] };
                s.Mesh.vertices = s.Verts;
                s.Mesh.triangles = tris;
                go.GetComponent<MeshFilter>().sharedMesh = s.Mesh;
                s.Renderer = go.GetComponent<MeshRenderer>();
                s.Renderer.shadowCastingMode = ShadowCastingMode.Off;
                s.Renderer.receiveShadows = false;
                go.SetActive(false);
                strands.Add(s);
            }
        }

        public int ActiveCount()
        {
            int n = 0;
            for (int i = 0; i < strands.Count; i++) if (strands[i].Alive) n++;
            return n;
        }

        public Mesh MeshAt(int i) { return strands[i].Mesh; }

        public void Spawn(Vector3 from, Vector3 to, int color)
        {
            Strand s = null;
            for (int i = 0; i < strands.Count && s == null; i++) if (!strands[i].Alive) s = strands[i];
            if (s == null)
            {
                s = strands[next];
                next = (next + 1) % PoolSize;
            }
            s.From = from;
            s.To = to;
            s.Age = 0f;
            s.Alive = true;
            s.Renderer.sharedMaterial = Mats.Solid(Palette.Yarn[color], 0.2f);
            s.Go.SetActive(true);
            Rebuild(s);
        }

        public void Tick(float dt)
        {
            for (int i = 0; i < strands.Count; i++)
            {
                var s = strands[i];
                if (!s.Alive) continue;
                s.Age += dt;
                if (s.Age >= Duration)
                {
                    s.Alive = false;
                    s.Go.SetActive(false);
                    continue;
                }
                Rebuild(s);
            }
        }

        void Rebuild(Strand s)
        {
            float k = s.Age / Duration;
            float head = Mathf.Min(1f, k * 1.6f);
            float tail = Mathf.Max(0f, k * 1.6f - 0.6f);
            Vector3 control = (s.From + s.To) * 0.5f + Vector3.up * Arc;
            Vector3 view = cam != null ? cam.transform.forward : Vector3.forward;
            for (int i = 0; i < Points; i++)
            {
                float t = Mathf.Lerp(tail, head, (float)i / (Points - 1));
                float u = 1f - t;
                Vector3 p = u * u * s.From + 2f * u * t * control + t * t * s.To;
                Vector3 tangent = 2f * u * (control - s.From) + 2f * t * (s.To - control);
                Vector3 side = Vector3.Cross(tangent, view);
                side = side.sqrMagnitude > 1e-8f ? side.normalized * (Width * 0.5f) : Vector3.right * (Width * 0.5f);
                // Uç ve kuyruk sıfır genişlik değil: ince ama görünür (0.5 → 1 → 0.5).
                float taper = 0.5f + 0.5f * Mathf.Sin((float)i / (Points - 1) * Mathf.PI);
                s.Verts[i * 2] = p - side * taper;
                s.Verts[i * 2 + 1] = p + side * taper;
            }
            s.Mesh.vertices = s.Verts;
            Vector3 n = -view;
            for (int i = 0; i < s.Normals.Length; i++) s.Normals[i] = n;
            s.Mesh.normals = s.Normals;
            s.Mesh.RecalculateBounds();
        }
    }
}
