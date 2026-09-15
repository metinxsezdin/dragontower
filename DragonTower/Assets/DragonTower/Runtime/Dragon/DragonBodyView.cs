using System.Collections.Generic;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Gövdeyi her kare Body'den kurar (10 submesh: renk × açık/kapalı). Sarılan birimin yerinde 0.25 sn'de
    /// kapanan görsel bir boşluk kalır: boşluğun kafa tarafındaki birimler kalan boşluk kadar yukarıda çizilir.
    public sealed class DragonBodyView
    {
        public const float GapSeconds = 0.25f;
        public const float VisibleFromS = -2f;
        /// Boşluk tam açıkken sınır halkasının yarıçap kaybı.
        const float GapNeck = 0.6f;

        sealed class Gap
        {
            public int J;
            public float T;
        }

        readonly TubeMesh tube = new TubeMesh(Palette.Yarn.Length * 2);
        readonly List<TubeRing> rings = new List<TubeRing>(512);
        readonly List<Gap> gaps = new List<Gap>(32);
        readonly List<float> unitP = new List<float>(256);
        readonly List<int> unitSub = new List<int>(256);
        readonly List<float> unitNeck = new List<float>(256);
        readonly ModelSlot head;
        Body body;

        /// Outro: bütün gövde bu kadar birim aşağı çizilir.
        public float Sink;
        /// Outro: tüp yarıçap çarpanı.
        public float Thickness = 1f;
        /// Outro: kafayı DragonHeadRig taşır.
        public bool HeadLocked;

        public Transform Root { get; private set; }
        public float HeadP { get; private set; }

        public DragonBodyView(Transform parent, ModelSlot head)
        {
            var go = Objects.Create("dragon_body", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = tube.Mesh;
            go.GetComponent<MeshRenderer>().sharedMaterials = Mats.KnitSet();
            Root = go.transform;
            this.head = head;
        }

        public void SetBody(Body value)
        {
            body = value;
            gaps.Clear();
            Sink = 0f;
            Thickness = 1f;
            HeadLocked = false;
        }

        public int GapCount() { return gaps.Count; }
        public int RingCount() { return rings.Count; }
        public TubeRing RingAt(int i) { return rings[i]; }
        public TubeMesh Tube() { return tube; }

        /// Yeni boşluk j < w.J birimlerini iter. Daha eski ve daha aşağıdaki boşluklar bir indeks yukarı kayar.
        public void OnWound(Wound w)
        {
            for (int i = 0; i < gaps.Count; i++) if (w.J < gaps[i].J) gaps[i].J--;
            gaps.Add(new Gap { J = w.J, T = 0f });
        }

        public void Tick(float dt)
        {
            if (body == null) return;
            for (int i = gaps.Count - 1; i >= 0; i--)
            {
                gaps[i].T += dt;
                if (gaps[i].T >= GapSeconds) gaps.RemoveAt(i);
            }
            Rebuild();
        }

        public float VisualP(int j)
        {
            float p = body.H - j - Sink;
            for (int i = 0; i < gaps.Count; i++) if (j < gaps[i].J) p += Remaining(gaps[i]);
            return p;
        }

        static float Remaining(Gap g)
        {
            float k = Mathf.Clamp01(g.T / GapSeconds);
            return 1f - k * k * (3f - 2f * k);
        }

        float NeckAt(int j)
        {
            float neck = 1f;
            for (int i = 0; i < gaps.Count; i++)
                if (gaps[i].J - 1 == j) neck = Mathf.Min(neck, 1f - GapNeck * Remaining(gaps[i]));
            return neck;
        }

        void Rebuild()
        {
            unitP.Clear();
            unitSub.Clear();
            unitNeck.Clear();
            int j = 0;
            bool done = false;
            for (int k = 0; k < body.SegmentCount() && !done; k++)
            {
                var seg = body.SegmentAt(k);
                for (int u = 0; u < seg.Length; u++, j++)
                {
                    float p = VisualP(j);
                    if (p < VisibleFromS) { done = true; break; }
                    bool open = Sink <= 0f && Helix.IsOpen(body.H - j);
                    unitP.Add(p);
                    unitSub.Add(seg.Color * 2 + (open ? 1 : 0));
                    unitNeck.Add(NeckAt(j));
                }
            }

            rings.Clear();
            float radius = HelixGeometry.TubeRadius * Thickness;
            for (int i = unitP.Count - 1; i >= 0; i--)
            {
                rings.Add(new TubeRing(unitP[i] - 0.5f, radius * unitNeck[i], unitSub[i]));
                rings.Add(new TubeRing(unitP[i], radius, unitSub[i]));
            }
            if (unitP.Count > 0)
            {
                HeadP = unitP[0] + 0.5f;
                rings.Add(new TubeRing(HeadP, radius, unitSub[0]));
            }
            tube.Build(rings);

            if (HeadLocked || head == null || unitP.Count == 0) return;
            head.transform.localPosition = HelixGeometry.Point(HeadP);
            head.transform.localRotation = Quaternion.LookRotation(HelixGeometry.Tangent(HeadP), Vector3.up);
        }
    }
}
