using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class SanityTests
    {
        [Test]
        public void LogicAssemblyIsReferenced()
        {
            Assert.AreEqual("Dragon Tower", DragonTowerInfo.Name);
        }
    }
}
