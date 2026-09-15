using UnityEngine;

namespace DragonTower
{
    /// Tüpün altında helezon şerit. Üst yüzü tüp merkezinin TubeRadius altında; bir birimlik adımlarla.
    public static class RampMesh
    {
        public const float InnerRadius = 0.9f;
        public const float OuterRadius = 1.62f;
        public const float Thickness = 0.1f;

        public static Mesh Build(float fromS, float toS)
        {
            var b = new MeshBuilder();
            Vector3 up = Vector3.up;
            for (float s = fromS; s < toS; s += 1f)
            {
                float s1 = Mathf.Min(toS, s + 1f);
                Vector3 o0 = HelixGeometry.Outward(s), o1 = HelixGeometry.Outward(s1);
                float y0 = HelixGeometry.Point(s).y - HelixGeometry.TubeRadius;
                float y1 = HelixGeometry.Point(s1).y - HelixGeometry.TubeRadius;
                Vector3 ti0 = o0 * InnerRadius + up * y0, to0 = o0 * OuterRadius + up * y0;
                Vector3 ti1 = o1 * InnerRadius + up * y1, to1 = o1 * OuterRadius + up * y1;
                Vector3 bi0 = ti0 - up * Thickness, bo0 = to0 - up * Thickness;
                Vector3 bi1 = ti1 - up * Thickness, bo1 = to1 - up * Thickness;
                b.Quad(ti0, to0, to1, ti1, up);
                b.Quad(bi0, bi1, bo1, bo0, -up);
                b.Quad(to0, bo0, bo1, to1, (o0 + o1).normalized);
            }
            return b.Build("ramp");
        }
    }
}
