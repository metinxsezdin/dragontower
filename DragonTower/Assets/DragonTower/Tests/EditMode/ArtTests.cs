using NUnit.Framework;
using UnityEngine;

namespace DragonTower.Tests
{
    public class ArtTests
    {
        [Test]
        public void KnitPatternTilesAndStaysInRange()
        {
            for (float y = 0f; y < KnitPattern.Size; y += 13.7f)
                for (float x = 0f; x < KnitPattern.Size; x += 11.3f)
                {
                    float h = KnitPattern.Height(x, y);
                    Assert.That(h, Is.InRange(0f, 1f));
                    Assert.AreEqual(h, KnitPattern.Height(x + KnitPattern.Size, y), 1e-3f);
                    Assert.AreEqual(h, KnitPattern.Height(x, y + KnitPattern.Size), 1e-3f);
                }
            float cell = (float)KnitPattern.Size / KnitPattern.Stitches;
            Assert.Greater(KnitPattern.Height(cell * 0.3f, cell * 0.5f), 0.9f, "sol bacağın merkezi");
        }

        [Test]
        public void KnitMaterialsExistWithNormalMapAndGlowVariant()
        {
            var knit = Resources.Load<Material>("Materials/Knit");
            var glow = Resources.Load<Material>("Materials/KnitGlow");
            Assert.IsNotNull(knit);
            Assert.IsNotNull(glow);
            Assert.IsTrue(knit.IsKeywordEnabled("_NORMALMAP"));
            Assert.IsNotNull(knit.GetTexture("_BumpMap"));
            Assert.IsNotNull(knit.GetTexture("_BaseMap"));
            Assert.IsFalse(knit.IsKeywordEnabled("_EMISSION"));
            Assert.IsTrue(glow.IsKeywordEnabled("_EMISSION"));
            Assert.IsTrue(glow.IsKeywordEnabled("_NORMALMAP"));
        }

        [Test]
        public void KnitIsCachedPerColorAndGlow()
        {
            Assert.AreSame(Mats.Knit(0, false), Mats.Knit(0, false));
            Assert.AreNotSame(Mats.Knit(0, false), Mats.Knit(1, false));
            Assert.AreNotSame(Mats.Knit(0, false), Mats.Knit(0, true));
            // _BaseColor lineer renk uzayında gamma↔lineer dönüşümden geçer: float kayması olur.
            var expected = Palette.Yarn[2];
            var actual = Mats.Knit(2, false).GetColor("_BaseColor");
            Assert.AreEqual(expected.r, actual.r, 1e-3f);
            Assert.AreEqual(expected.g, actual.g, 1e-3f);
            Assert.AreEqual(expected.b, actual.b, 1e-3f);
            Assert.AreEqual(expected.a, actual.a, 1e-3f);
        }

        [Test]
        public void KnitSetFollowsSubmeshOrder()
        {
            var set = Mats.KnitSet();
            Assert.AreEqual(Palette.Yarn.Length * 2, set.Length);
            Assert.AreSame(Mats.Knit(3, true), set[7]);
            Assert.AreSame(Mats.Knit(4, false), set[8]);
        }

        [Test]
        public void BackgroundMaterialHasPattern()
        {
            Assert.IsNotNull(Mats.Background);
            Assert.IsNotNull(Mats.Background.GetTexture("_BaseMap"));
        }
    }
}
