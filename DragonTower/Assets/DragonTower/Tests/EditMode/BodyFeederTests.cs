using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class BodyFeederTests
    {
        static void AssertWellFormed(Body body)
        {
            Assert.LessOrEqual(body.TailS(), Body.HiddenTail);
            for (int i = 0; i < body.SegmentCount(); i++)
            {
                var seg = body.SegmentAt(i);
                Assert.That(seg.Color, Is.InRange(0, Yarn.Colors - 1));
                if (i > 0) Assert.AreNotEqual(body.SegmentAt(i - 1).Color, seg.Color);
            }
        }

        [Test]
        public void FillsTailBelowHiddenLimitWithSegmentsInRange()
        {
            var body = new Body(140f);
            new BodyFeeder(7u).Fill(body);
            AssertWellFormed(body);
            for (int i = 0; i < body.SegmentCount(); i++)
                Assert.That(body.SegmentAt(i).Length, Is.InRange(BodyFeeder.MinLength, BodyFeeder.MaxLength));
        }

        [Test]
        public void KeepsTailHiddenWhileClimbing()
        {
            var body = new Body(140f);
            var feeder = new BodyFeeder(11u);
            feeder.Fill(body);
            for (int i = 0; i < 300; i++)
            {
                body.Advance(1.7f);
                feeder.Fill(body);
                AssertWellFormed(body);
            }
        }

        [Test]
        public void SameSeedBuildsSameBody()
        {
            var a = new Body(140f);
            var b = new Body(140f);
            new BodyFeeder(42u).Fill(a);
            new BodyFeeder(42u).Fill(b);
            Assert.AreEqual(a.SegmentCount(), b.SegmentCount());
            for (int i = 0; i < a.SegmentCount(); i++)
            {
                Assert.AreEqual(a.SegmentAt(i).Color, b.SegmentAt(i).Color);
                Assert.AreEqual(a.SegmentAt(i).Length, b.SegmentAt(i).Length);
            }
        }
    }
}
