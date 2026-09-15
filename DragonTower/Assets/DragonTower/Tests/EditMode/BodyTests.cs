using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class BodyTests
    {
        [Test]
        public void AppendMergesSameColorAndTracksUnits()
        {
            var body = new Body(100f);
            body.Append(0, 5);
            body.Append(0, 3);
            body.Append(1, 4);
            Assert.AreEqual(2, body.SegmentCount());
            Assert.AreEqual(8, body.SegmentAt(0).Length);
            Assert.AreEqual(12, body.TotalUnits);
            Assert.AreEqual(89f, body.TailS(), 1e-4f);
            Assert.AreEqual(0, body.ColorAt(7));
            Assert.AreEqual(1, body.ColorAt(8));
            Assert.AreEqual(-1, body.ColorAt(12));
            Assert.AreEqual(1, body.LastColor());
            Assert.AreEqual(-1, new Body(0f).LastColor());
        }

        [Test]
        public void WindOnePicksUnitClosestToCamera()
        {
            var body = new Body(100f);
            body.Append(0, 5);
            body.Append(1, 10);
            body.Append(2, 100);
            Wound w;
            Assert.IsTrue(body.WindOne(2, out w));
            Assert.AreEqual(20, w.J);
            Assert.AreEqual(80f, w.S, 1e-4f);
            Assert.AreEqual(2, w.Color);
            Assert.AreEqual(99f, body.H, 1e-4f);
        }

        [Test]
        public void HeadSideSlidesBackTailSideStays()
        {
            var body = new Body(100f);
            body.Append(0, 5);
            body.Append(1, 10);
            body.Append(2, 100);
            Wound w;
            body.WindOne(2, out w);
            Assert.AreEqual(0, body.ColorAt(4));
            Assert.AreEqual(95f, body.H - 4, 1e-4f);
            Assert.AreEqual(2, body.ColorAt(20));
            Assert.AreEqual(79f, body.H - 20, 1e-4f);
            Assert.AreEqual(114, body.TotalUnits);
            Assert.AreEqual(99, body.SegmentAt(2).Length);
        }

        [Test]
        public void TieGoesToHigherS()
        {
            var body = new Body(80.5f);
            body.Append(0, 50);
            Wound w;
            Assert.IsTrue(body.WindOne(0, out w));
            Assert.AreEqual(0, w.J);
            Assert.AreEqual(80.5f, w.S, 1e-4f);
        }

        [Test]
        public void EmptiedSegmentIsRemovedAndNeighboursJoin()
        {
            var body = new Body(82f);
            body.Append(0, 2);
            body.Append(1, 1);
            body.Append(0, 2);
            body.Append(3, 100);
            Wound w;
            Assert.IsTrue(body.WindOne(1, out w));
            Assert.AreEqual(2, body.SegmentCount());
            Assert.AreEqual(0, body.SegmentAt(0).Color);
            Assert.AreEqual(4, body.SegmentAt(0).Length);
            Assert.AreEqual(104, body.TotalUnits);
            Assert.AreEqual(81f, body.H, 1e-4f);
        }

        [Test]
        public void NoOpenUnitReturnsFalseAndChangesNothing()
        {
            var body = new Body(82f);
            body.Append(0, 200);
            Wound w;
            Assert.IsFalse(body.WindOne(1, out w));
            Assert.AreEqual(82f, body.H, 1e-4f);
            Assert.AreEqual(200, body.TotalUnits);

            var back = new Body(100f);
            back.Append(3, 15);
            back.Append(0, 300);
            Assert.IsFalse(back.WindOne(3, out w));
        }

        [Test]
        public void UnitsBelowZeroAreNeverWound()
        {
            var body = new Body(3f);
            body.Append(1, 50);
            int wound = 0;
            Wound w;
            while (body.WindOne(1, out w))
            {
                Assert.GreaterOrEqual(w.S, 0f);
                wound++;
            }
            Assert.AreEqual(4, wound);
            Assert.AreEqual(-1f, body.H, 1e-4f);
        }

        [Test]
        public void CountsOpenAndVisibleUnitsPerColor()
        {
            var body = new Body(80f);
            body.Append(0, 6);
            body.Append(1, 10);
            body.Append(2, 100);
            var open = new int[Yarn.Colors];
            body.CountOpen(open);
            Assert.AreEqual(6, open[0]);
            Assert.AreEqual(0, open[1]);
            Assert.AreEqual(17, open[2]);
            var visible = new int[Yarn.Colors];
            body.CountVisible(visible);
            Assert.AreEqual(6, visible[0]);
            Assert.AreEqual(10, visible[1]);
            Assert.AreEqual(65, visible[2]);
        }

        [Test]
        public void AdvanceMovesHead()
        {
            var body = new Body(10f);
            body.Advance(2.5f);
            Assert.AreEqual(12.5f, body.H, 1e-4f);
        }
    }
}
