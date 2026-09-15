using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower.Tests
{
    public class HelixGeometryTests
    {
        [Test]
        public void ZeroFacesCameraOnMinusZ()
        {
            var p = HelixGeometry.Point(0f);
            Assert.AreEqual(0f, p.x, 1e-4f);
            Assert.AreEqual(HelixGeometry.BaseY, p.y, 1e-4f);
            Assert.AreEqual(-HelixGeometry.Radius, p.z, 1e-4f);
        }

        [Test]
        public void QuarterTurnIsOnPlusXAndRisesQuarterTurnHeight()
        {
            var p = HelixGeometry.Point(10f);
            Assert.AreEqual(HelixGeometry.Radius, p.x, 1e-4f);
            Assert.AreEqual(HelixGeometry.BaseY + HelixGeometry.TurnHeight * 0.25f, p.y, 1e-4f);
            Assert.AreEqual(0f, p.z, 1e-4f);
        }

        [Test]
        public void TangentMatchesFiniteDifferenceAndIsPerpendicularToOutward()
        {
            for (float s = -10f; s < 210f; s += 7.3f)
            {
                var diff = (HelixGeometry.Point(s + 0.01f) - HelixGeometry.Point(s)).normalized;
                Assert.Greater(Vector3.Dot(diff, HelixGeometry.Tangent(s)), 0.999f, "s=" + s);
                Assert.AreEqual(0f, Vector3.Dot(HelixGeometry.Outward(s), HelixGeometry.Tangent(s)), 1e-4f);
            }
        }

        [Test]
        public void TopIsFiveTurnsAboveBase()
        {
            Assert.AreEqual(HelixGeometry.BaseY + 5f * HelixGeometry.TurnHeight, HelixGeometry.TopY(), 1e-4f);
            Assert.AreEqual(200f, Helix.TopS, 1e-4f);
        }
    }
}
