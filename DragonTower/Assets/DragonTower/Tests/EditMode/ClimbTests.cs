using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class ClimbTests
    {
        static ClimbConfig NoAdapt() { return new ClimbConfig { AdaptRate = 0f }; }

        [Test]
        public void SpeedRampsFromTwoToFourOverFortyFiveSeconds()
        {
            var climb = new Climb(NoAdapt());
            var body = new Body(0f);
            Assert.AreEqual(2f, climb.Speed(), 1e-4f);
            climb.Tick(22.5f, body);
            Assert.AreEqual(3f, climb.Speed(), 1e-4f);
            climb.Tick(30f, body);
            Assert.AreEqual(4f, climb.Speed(), 1e-4f);
        }

        [Test]
        public void TickAdvancesBodyBySpeedTimesDt()
        {
            var climb = new Climb(NoAdapt());
            var body = new Body(140f);
            climb.Tick(0.5f, body);
            Assert.AreEqual(140f + climb.Speed() * 0.5f, body.H, 1e-3f);
        }

        [Test]
        public void PausedClimbDoesNothing()
        {
            var climb = new Climb(new ClimbConfig());
            climb.Paused = true;
            var body = new Body(140f);
            climb.Tick(5f, body);
            Assert.AreEqual(140f, body.H, 1e-4f);
            Assert.AreEqual(0f, climb.Elapsed, 1e-4f);
        }

        [Test]
        public void ScaleRisesToMaxWhenHeadLags()
        {
            var climb = new Climb(new ClimbConfig());
            var body = new Body(140f);
            for (int i = 0; i < 2000; i++)
            {
                float before = body.H;
                climb.Tick(0.05f, body);
                body.Advance(before - body.H); // oyuncu her şeyi geri itiyor
                Assert.That(climb.Scale, Is.InRange(0.6f, 1.4f));
            }
            Assert.AreEqual(1.4f, climb.Scale, 1e-3f);
        }

        [Test]
        public void ScaleFallsToMinWhenHeadIsAhead()
        {
            var climb = new Climb(new ClimbConfig());
            var body = new Body(199f);
            for (int i = 0; i < 2000; i++)
            {
                float before = body.H;
                climb.Tick(0.05f, body);
                body.Advance(before - body.H);
                Assert.That(climb.Scale, Is.InRange(0.6f, 1.4f));
            }
            Assert.AreEqual(0.6f, climb.Scale, 1e-3f);
        }

        [Test]
        public void DangerAndLossFollowHead()
        {
            var climb = new Climb(new ClimbConfig());
            Assert.AreEqual(0f, climb.Danger(new Body(140f)), 1e-4f);
            Assert.AreEqual(0.5f, climb.Danger(new Body(170f)), 1e-4f);
            Assert.AreEqual(1f, climb.Danger(new Body(250f)), 1e-4f);
            Assert.AreEqual(0f, climb.Danger(new Body(100f)), 1e-4f);
            Assert.IsFalse(climb.Lost(new Body(199.9f)));
            Assert.IsTrue(climb.Lost(new Body(200f)));
        }
    }
}
