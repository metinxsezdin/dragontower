using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower.Tests
{
    public class WorldTests
    {
        World world;

        [SetUp] public void SetUp() { world = WorldBuilder.Build(null); }
        [TearDown] public void TearDown() { Object.DestroyImmediate(world.Root.gameObject); }

        static Transform Child(Transform t, string name)
        {
            for (int i = 0; i < t.childCount; i++) if (t.GetChild(i).name == name) return t.GetChild(i);
            return null;
        }

        [Test]
        public void BuildsCameraLightTowerTrayHeadAndBackground()
        {
            Assert.IsNotNull(world.Camera);
            Assert.AreEqual(WorldBuilder.CameraFov, world.Camera.fieldOfView, 1e-4f);
            Assert.IsNotNull(world.Key);
            Assert.IsNotNull(Child(world.Tower.Root, "column"));
            Assert.IsNotNull(Child(world.Tower.Root, "ramp"));
            Assert.IsNotNull(Child(world.Tower.Root, "cap"));
            for (int i = 0; i < Slots.Count; i++) Assert.IsNotNull(Child(world.SlotBar, "slot_" + i));
            Assert.IsNotNull(world.TrayBase);
            Assert.IsNotNull(world.Background);
        }

        [Test]
        public void HeadAndSpoolFollowModelSlotContract()
        {
            foreach (var part in new[] { "head", "jaw", "horn_l", "horn_r" }) Assert.IsNotNull(world.Head.Part(part), part);
            var spool = Placeholders.Spool(world.Root, 2);
            foreach (var part in new[] { "base", "thread", "cap" }) Assert.IsNotNull(spool.Part(part), part);
        }

        [Test]
        public void CapSitsAboveTheTopOfTheTube()
        {
            Assert.Greater(TowerView.CapBottomY(), HelixGeometry.TopY() + HelixGeometry.TubeRadius);
            Assert.AreEqual(TowerView.CapBottomY() + 0.5f, TowerView.CapTopY(), 1e-4f);
        }

        [Test]
        public void TrayLayoutRunsLeftToRightAndRowsComeTowardCamera()
        {
            for (int i = 1; i < Slots.Count; i++) Assert.Greater(TrayLayout.Slot(i).x, TrayLayout.Slot(i - 1).x);
            Assert.AreEqual(0f, (TrayLayout.Slot(1) + TrayLayout.Slot(2)).x, 1e-4f);
            for (int row = 1; row < Tray.Depth; row++)
            {
                Assert.Less(TrayLayout.Queue(1, row).z, TrayLayout.Queue(1, row - 1).z);
                Assert.Less(TrayLayout.Queue(1, row).y, TrayLayout.Queue(1, row - 1).y);
            }
            Assert.Less(TrayLayout.Queue(0, 0).z, TrayLayout.Slot(0).z, "tabla slot barının önünde");
        }

        [Test]
        public void BackgroundQuadFacesCamera()
        {
            var mesh = world.Background.GetComponent<MeshFilter>().sharedMesh;
            var v = mesh.vertices;
            var t = mesh.triangles;
            var face = world.Background.TransformDirection(Vector3.Cross(v[t[1]] - v[t[0]], v[t[2]] - v[t[0]]));
            Assert.Greater(Vector3.Dot(face, world.Camera.transform.position - world.Background.position), 0f);
            Assert.AreEqual(4, mesh.uv.Length);
        }

        [Test]
        public void RampTopRunsUnderTheTube()
        {
            var mesh = RampMesh.Build(0f, 40f);
            Assert.Greater(mesh.vertexCount, 0);
            float expected = HelixGeometry.Point(0f).y - HelixGeometry.TubeRadius;
            bool found = false;
            foreach (var p in mesh.vertices)
                if (Mathf.Abs(p.y - expected) < 1e-3f && Mathf.Abs(new Vector2(p.x, p.z).magnitude - RampMesh.OuterRadius) < 1e-3f) found = true;
            Assert.IsTrue(found, "s = 0'da dış kenar üst köşesi yok");
        }
    }
}
