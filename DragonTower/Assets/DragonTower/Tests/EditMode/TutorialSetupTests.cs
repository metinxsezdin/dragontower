using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class TutorialSetupTests
    {
        static void Build(out Body body, out Tray tray)
        {
            body = new Body(Helix.TopS - Helix.StartGap);
            tray = new Tray();
            TutorialSetup.Build(body, tray);
        }

        [Test]
        public void BodyTailIsHiddenAndNeighbourColorsDiffer()
        {
            Body body; Tray tray;
            Build(out body, out tray);
            Assert.AreEqual(171, body.TotalUnits);
            Assert.AreEqual(-30f, body.TailS(), 1e-4f);
            for (int i = 1; i < body.SegmentCount(); i++)
                Assert.AreNotEqual(body.SegmentAt(i - 1).Color, body.SegmentAt(i).Color);
        }

        [Test]
        public void OpenUnitsMakeRedTheBestFrontSpool()
        {
            Body body; Tray tray;
            Build(out body, out tray);
            var open = new int[Yarn.Colors];
            body.CountOpen(open);
            Assert.AreEqual(11, open[0]); // kırmızı j55–65: ikinci pencere tamamen
            Assert.AreEqual(7, open[1]);
            Assert.AreEqual(9, open[2]);
            Assert.AreEqual(12, open[3]);  // mavi en çok ama ön sırada mavi makara yok
            Assert.AreEqual(0, open[4]);
        }

        [Test]
        public void TrayFrontRowAndDepth()
        {
            Body body; Tray tray;
            Build(out body, out tray);
            for (int col = 0; col < Tray.Columns; col++) Assert.AreEqual(Tray.Depth, tray.QueueLength(col));
            Assert.AreEqual(2, tray.Front(0).Color);
            Assert.AreEqual(10, tray.Front(0).Capacity);
            Assert.AreEqual(0, tray.Front(1).Color);
            Assert.AreEqual(12, tray.Front(1).Capacity);
            Assert.AreEqual(1, tray.Front(2).Color);
            Assert.AreEqual(9, tray.Front(2).Capacity);
            Assert.AreEqual(4, tray.At(1, 1).Color);
        }
    }
}
