using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower.Tests
{
    public class DragonBodyViewTests
    {
        Transform root;
        ModelSlot head;
        DragonBodyView view;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            root = Objects.Create("test_root").transform;
            head = Placeholders.DragonHead(root);
            view = new DragonBodyView(root, head);
        }

        [TearDown] public void TearDown() { Tween.KillAll(); Object.DestroyImmediate(root.gameObject); }

        static Body TutorialBody()
        {
            var body = new Body(140f);
            TutorialSetup.Build(body, new Tray());
            return body;
        }

        [Test]
        public void BuildsTwoRingsPerVisibleUnitPlusHeadRing()
        {
            view.SetBody(TutorialBody());
            view.Tick(0f);
            // p = 140 − j ≥ −2 → j 0–142 → 143 birim.
            Assert.AreEqual(143 * 2 + 1, view.RingCount());
            Assert.AreEqual(view.RingCount() * (TubeMesh.Sides + 1), view.Tube().VertexCount());
            Assert.AreEqual(Palette.Yarn.Length * 2, view.Tube().Mesh.subMeshCount);
            Assert.AreEqual(140.5f, view.HeadP, 1e-4f);
        }

        [Test]
        public void OpenUnitsUseGlowSubmesh()
        {
            view.SetBody(TutorialBody());
            view.Tick(0f);
            // Halkalar kuyruktan kafaya: j birimi (142 − j) * 2 ve +1 indekslerinde.
            Assert.AreEqual(0 * 2 + 1, view.RingAt((142 - 60) * 2).Sub, "j60 kırmızı, açık");
            Assert.AreEqual(4 * 2 + 0, view.RingAt((142 - 70) * 2).Sub, "j70 yeşil, s 70 kapalı");
        }

        [Test]
        public void WoundGapClosesOverQuarterSecond()
        {
            var body = new Body(85f);
            body.Append(0, 30);
            body.Append(3, 200);
            view.SetBody(body);
            view.Tick(0f);
            Assert.AreEqual(85.5f, view.HeadP, 1e-4f);

            Wound w;
            Assert.IsTrue(body.WindOne(0, out w));
            view.OnWound(w);
            view.Tick(0f);
            Assert.AreEqual(85.5f, view.HeadP, 1e-4f, "boşluk henüz açık: kafa yerinde");
            view.Tick(DragonBodyView.GapSeconds * 0.5f);
            Assert.AreEqual(85f, view.HeadP, 1e-3f);
            view.Tick(DragonBodyView.GapSeconds);
            Assert.AreEqual(84.5f, view.HeadP, 1e-4f);
            Assert.AreEqual(0, view.GapCount());
        }

        [Test]
        public void LaterWindAboveShiftsOlderGapIndex()
        {
            var body = new Body(100f);
            body.Append(0, 300);
            view.SetBody(body);
            view.OnWound(new Wound { J = 5, S = 95f, Color = 0 });
            view.OnWound(new Wound { J = 3, S = 97f, Color = 0 });
            Assert.AreEqual(2f, view.VisualP(2) - (body.H - 2), 1e-4f);
            Assert.AreEqual(1f, view.VisualP(3) - (body.H - 3), 1e-4f);
            Assert.AreEqual(0f, view.VisualP(4) - (body.H - 4), 1e-4f);
        }

        [Test]
        public void HeadFollowsHelixUnlessLocked()
        {
            view.SetBody(TutorialBody());
            view.Tick(0f);
            Assert.Less((head.transform.localPosition - HelixGeometry.Point(view.HeadP)).magnitude, 1e-3f);
            Assert.Greater(Vector3.Dot(head.transform.forward, HelixGeometry.Tangent(view.HeadP)), 0.99f);

            view.HeadLocked = true;
            head.transform.localPosition = Vector3.zero;
            view.Tick(0f);
            Assert.AreEqual(Vector3.zero, head.transform.localPosition);
        }

        [Test]
        public void SinkLowersBodyAndTurnsGlowOff()
        {
            view.SetBody(TutorialBody());
            view.Sink = 10f;
            view.Tick(0f);
            Assert.AreEqual(130.5f, view.HeadP, 1e-4f);
            for (int i = 0; i < view.RingCount(); i++) Assert.AreEqual(0, view.RingAt(i).Sub % 2);
        }

        [Test]
        public void RoarOpensAndClosesJaw()
        {
            var rig = new DragonHeadRig(head);
            rig.Roar(0.7f);
            Tween.Step(0.35f);
            Assert.AreEqual(35f, rig.JawAngle(), 1f);
            Tween.Step(0.5f);
            Assert.AreEqual(0f, rig.JawAngle(), 1e-3f);
        }

        [Test]
        public void ClimbOntoEndsAtTarget()
        {
            var rig = new DragonHeadRig(head);
            bool done = false;
            var target = new Vector3(0f, TowerView.CapTopY(), 0f);
            rig.ClimbOnto(target, 0.8f, () => done = true);
            Tween.Step(0.4f);
            Tween.Step(0.5f);
            Assert.IsTrue(done);
            Assert.Less((head.transform.localPosition - target).magnitude, 1e-3f);
        }
    }
}
