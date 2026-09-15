using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Mor kule: sütun, helezon rampa ve kapak diski. Kapak zafer anında parlar.
    public sealed class TowerView
    {
        public const float ColumnRadius = 0.92f;
        public const float CapRadius = 1.75f;
        public const float CapHeight = 0.5f;
        const float ColumnBottom = -3f;

        readonly Material capMat;

        public Transform Root { get; private set; }

        public static float CapBottomY() { return HelixGeometry.TopY() + HelixGeometry.TubeRadius + 0.12f; }
        public static float CapTopY() { return CapBottomY() + CapHeight; }

        public TowerView(Transform parent)
        {
            Root = Placeholders.Node(parent, "tower", Vector3.zero, Vector3.zero);
            Placeholders.Part(Root, "column", ProcMesh.Cylinder(ColumnRadius, CapBottomY() - ColumnBottom, 32),
                Mats.Solid(Palette.TowerDark, 0.3f), new Vector3(0f, ColumnBottom, 0f), Vector3.one, Vector3.zero);
            Placeholders.Part(Root, "ramp", RampMesh.Build(-60f, Helix.TopS + 6f),
                Mats.Solid(Palette.Tower, 0.3f), Vector3.zero, Vector3.one, Vector3.zero);
            capMat = Mats.Emissive(Palette.Tower, Color.black);
            Placeholders.Part(Root, "cap", ProcMesh.Cylinder(CapRadius, CapHeight, 48), capMat,
                new Vector3(0f, CapBottomY(), 0f), Vector3.one, Vector3.zero);
        }

        public void SetGlow(float amount)
        {
            capMat.SetColor("_EmissionColor", Palette.Tower * (Mathf.Clamp01(amount) * 1.5f));
        }
    }
}
