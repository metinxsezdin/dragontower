using System.Collections.Generic;
using DragonTower.Logic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DragonTower
{
    /// Primitive birleşimi yer tutucular. Parça adları ModelSlot sözleşmesidir (README tablosu).
    public static class Placeholders
    {
        public const float SpoolCapY = 0.46f;

        static Mesh box, sphere, cone, quad;
        static readonly Dictionary<long, Mesh> Cylinders = new Dictionary<long, Mesh>();

        public static Mesh Box { get { return box != null ? box : (box = ProcMesh.Box(Vector3.one)); } }
        public static Mesh Sphere { get { return sphere != null ? sphere : (sphere = ProcMesh.Sphere(0.5f, 18, 12)); } }
        public static Mesh Cone { get { return cone != null ? cone : (cone = ProcMesh.Frustum(0.5f, 0f, 1f, 16)); } }
        public static Mesh Quad { get { return quad != null ? quad : (quad = BuildQuad()); } }

        public static Mesh Cylinder(float r, float h)
        {
            long key = ((long)(r * 1000f) << 24) | (long)(h * 1000f);
            Mesh m;
            if (Cylinders.TryGetValue(key, out m) && m != null) return m;
            m = ProcMesh.Cylinder(r, h, 24);
            Cylinders[key] = m;
            return m;
        }

        public static Transform Node(Transform parent, string name, Vector3 pos, Vector3 euler)
        {
            var t = Objects.Create(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localEulerAngles = euler;
            return t;
        }

        public static Transform Part(Transform parent, string name, Mesh mesh, Material mat, Vector3 pos, Vector3 scale, Vector3 euler)
        {
            var go = Objects.Create(name, typeof(MeshFilter), typeof(MeshRenderer));
            var t = go.transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localScale = scale;
            t.localEulerAngles = euler;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return t;
        }

        /// Köken: boyun bağlantısı; ileri +Z (DragonBodyView helis teğetine bakar). Çene menteşesi arkada.
        public static ModelSlot DragonHead(Transform parent)
        {
            var slot = ModelSlot.Create("dragon_head", parent);
            var skin = Mats.Solid(Palette.Dragon, 0.35f);
            var horn = Mats.Solid(Palette.Horn, 0.4f);
            var eye = Mats.Solid(Color.white, 0.8f);
            var c = slot.Content;
            var head = Part(c, "head", Sphere, skin, new Vector3(0f, 0.1f, 0.25f), new Vector3(0.62f, 0.5f, 0.78f), Vector3.zero);
            Part(head, "snout", Sphere, skin, new Vector3(0f, -0.1f, 0.45f), new Vector3(0.7f, 0.6f, 0.6f), Vector3.zero);
            Part(head, "eye_l", Sphere, eye, new Vector3(-0.3f, 0.25f, 0.2f), Vector3.one * 0.22f, Vector3.zero);
            Part(head, "eye_r", Sphere, eye, new Vector3(0.3f, 0.25f, 0.2f), Vector3.one * 0.22f, Vector3.zero);
            var jaw = Node(c, "jaw", new Vector3(0f, -0.06f, 0.05f), Vector3.zero);
            Part(jaw, "jaw_mesh", Box, skin, new Vector3(0f, -0.05f, 0.35f), new Vector3(0.36f, 0.1f, 0.55f), Vector3.zero);
            Part(c, "horn_l", Cone, horn, new Vector3(-0.18f, 0.32f, 0.1f), new Vector3(0.12f, 0.35f, 0.12f), new Vector3(-35f, 0f, 20f));
            Part(c, "horn_r", Cone, horn, new Vector3(0.18f, 0.32f, 0.1f), new Vector3(0.12f, 0.35f, 0.12f), new Vector3(-35f, 0f, -20f));
            return slot;
        }

        /// Köken: taban merkezi. thread ölçeği doluluğu gösterir (SpoolView). cap: sayı diski.
        public static ModelSlot Spool(Transform parent, int color)
        {
            var slot = ModelSlot.Create("spool", parent);
            var body = Mats.Solid(Palette.Yarn[color], 0.35f);
            var c = slot.Content;
            Part(c, "base", Cylinder(0.2f, 0.08f), body, Vector3.zero, Vector3.one, Vector3.zero);
            Part(c, "thread", Cylinder(0.17f, 0.38f), Mats.Solid(Palette.Yarn[color], 0.15f), new Vector3(0f, 0.08f, 0f), Vector3.one, Vector3.zero);
            Part(c, "cap", Cylinder(0.22f, 0.07f), Mats.Solid(Palette.SpoolCap, 0.4f), new Vector3(0f, SpoolCapY - 0.07f, 0f), Vector3.one, Vector3.zero);
            return slot;
        }

        public static Transform SlotBar(Transform parent)
        {
            var root = Node(parent, "slot_bar", TrayLayout.SlotBarCenter, Vector3.zero);
            var wood = Mats.Solid(Palette.Wood, 0.25f);
            var gold = Mats.Solid(Palette.Gold, 0.7f);
            var cushion = Mats.Solid(Palette.Cushion, 0.2f);
            float width = TrayLayout.SlotSpacing * Slots.Count + 0.2f;
            Part(root, "base", Box, wood, new Vector3(0f, -0.15f, 0f), new Vector3(width, 0.16f, 0.95f), Vector3.zero);
            float s = TrayLayout.SlotSpacing - 0.1f;
            for (int i = 0; i < Slots.Count; i++)
            {
                var slot = Node(root, "slot_" + i, TrayLayout.Slot(i) - TrayLayout.SlotBarCenter, Vector3.zero);
                Part(slot, "cushion", Box, cushion, new Vector3(0f, -0.04f, 0f), new Vector3(s - 0.08f, 0.06f, s - 0.08f), Vector3.zero);
                Part(slot, "frame_n", Box, gold, new Vector3(0f, -0.02f, s * 0.5f), new Vector3(s, 0.08f, 0.05f), Vector3.zero);
                Part(slot, "frame_s", Box, gold, new Vector3(0f, -0.02f, -s * 0.5f), new Vector3(s, 0.08f, 0.05f), Vector3.zero);
                Part(slot, "frame_e", Box, gold, new Vector3(s * 0.5f, -0.02f, 0f), new Vector3(0.05f, 0.08f, s), Vector3.zero);
                Part(slot, "frame_w", Box, gold, new Vector3(-s * 0.5f, -0.02f, 0f), new Vector3(0.05f, 0.08f, s), Vector3.zero);
            }
            return root;
        }

        /// Sıra 0–1'in altında eğimli plaka; sıra 2–3'ü örten kutu.
        public static Transform TrayBase(Transform parent)
        {
            var root = Node(parent, "tray", TrayLayout.Queue(1, 0), Vector3.zero);
            var wood = Mats.Solid(Palette.Wood, 0.25f);
            float width = TrayLayout.ColumnSpacing * Tray.Columns + 0.2f;
            float slope = Mathf.Atan2(-TrayLayout.RowStep.y, -TrayLayout.RowStep.z) * Mathf.Rad2Deg;
            Part(root, "plate", Box, wood, TrayLayout.RowStep * 0.5f + new Vector3(0f, -0.06f, 0f), new Vector3(width, 0.1f, 1.4f), new Vector3(-slope, 0f, 0f));
            Part(root, "box", Box, wood, new Vector3(0f, -0.45f, -1.6f), new Vector3(width + 0.1f, 1.1f, 1.5f), Vector3.zero);
            return root;
        }

        public static Transform Background(Transform parent)
        {
            var t = Part(parent, "background", Quad, Mats.Background, new Vector3(0f, 2.6f, 9f), new Vector3(9f, 18f, 1f), Vector3.zero);
            var r = t.GetComponent<MeshRenderer>();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return t;
        }

        /// XY düzleminde birim kare, ön yüzü −Z'ye (kameraya) bakar.
        static Mesh BuildQuad()
        {
            var m = new Mesh { name = "quad" };
            m.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(0.5f, -0.5f, 0f) };
            m.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
            m.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            m.RecalculateBounds();
            return m;
        }
    }
}
