using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class TrayTests
    {
        [Test]
        public void QueueIsFirstInFirstOutPerColumn()
        {
            var tray = new Tray();
            var a = new Spool(0, 8);
            var b = new Spool(1, 9);
            tray.Push(2, a);
            tray.Push(2, b);
            Assert.AreEqual(2, tray.QueueLength(2));
            Assert.AreEqual(0, tray.QueueLength(0));
            Assert.AreSame(a, tray.Front(2));
            Assert.AreSame(b, tray.At(2, 1));
            Assert.IsNull(tray.At(2, 2));
            Assert.AreSame(a, tray.Pop(2));
            Assert.AreSame(b, tray.Front(2));
            Assert.IsNull(tray.Pop(0));
        }

        [Test]
        public void ReplaceSwapsSpoolInPlace()
        {
            var tray = new Tray();
            for (int i = 0; i < Tray.Depth; i++) tray.Push(1, new Spool(i % Yarn.Colors, 8));
            var c = new Spool(4, 20);
            tray.Replace(1, 3, c);
            Assert.AreSame(c, tray.At(1, 3));
            Assert.AreEqual(Tray.Depth, tray.QueueLength(1));
        }
    }
}
