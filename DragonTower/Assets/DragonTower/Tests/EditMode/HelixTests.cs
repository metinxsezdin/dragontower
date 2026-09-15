using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class HelixTests
    {
        [Test]
        public void AngleWrapsEveryFortyUnits()
        {
            Assert.AreEqual(0f, Helix.AngleDegrees(0f), 1e-4f);
            Assert.AreEqual(90f, Helix.AngleDegrees(10f), 1e-4f);
            Assert.AreEqual(0f, Helix.AngleDegrees(80f), 1e-4f);
            Assert.AreEqual(315f, Helix.AngleDegrees(-5f), 1e-4f);
        }

        [Test]
        public void FacingOffsetIsDistanceToCameraDirection()
        {
            Assert.AreEqual(0f, Helix.FacingOffset(120f), 1e-4f);
            Assert.AreEqual(45f, Helix.FacingOffset(85f), 1e-4f);
            Assert.AreEqual(45f, Helix.FacingOffset(75f), 1e-4f);
            Assert.AreEqual(180f, Helix.FacingOffset(100f), 1e-4f);
        }

        [Test]
        public void OpenWindowIsPlusMinusFiftyDegreesAboveZero()
        {
            Assert.IsTrue(Helix.IsOpen(80f));
            Assert.IsTrue(Helix.IsOpen(85f));     // 45°
            Assert.IsFalse(Helix.IsOpen(86f));    // 54°
            Assert.IsTrue(Helix.IsOpen(5f));
            Assert.IsTrue(Helix.IsOpen(0f));
            Assert.IsFalse(Helix.IsOpen(-1f));    // tabla örtme çizgisinin altı
            Assert.IsFalse(Helix.IsOpen(100f));   // arka yüz
        }

        [Test]
        public void StartHeadIsSixtyUnitsBelowTop()
        {
            Assert.AreEqual(140f, Helix.TopS - Helix.StartGap, 1e-4f);
        }
    }
}
