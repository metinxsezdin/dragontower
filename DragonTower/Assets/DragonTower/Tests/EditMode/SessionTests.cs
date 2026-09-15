using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class SessionTests
    {
        static Session Tutorial() { return new Session(1u, true); }

        [Test]
        public void StartsPausedWithTutorialLayout()
        {
            var s = Tutorial();
            Assert.IsTrue(s.Climb.Paused);
            Assert.AreEqual(140f, s.Body.H, 1e-4f);
            Assert.AreEqual(0, s.Tray.Front(1).Color);
            Assert.IsFalse(s.Lost());
        }

        [Test]
        public void TapMovesFrontSpoolToLeftmostSlotAndRefillsQueue()
        {
            var s = Tutorial();
            Assert.AreEqual(0, s.Tap(1));
            Assert.AreEqual(0, s.Slots.At(0).Color);
            Assert.AreEqual(12, s.Slots.At(0).Capacity);
            Assert.AreEqual(4, s.Tray.Front(1).Color);
            Assert.AreEqual(Tray.Depth, s.Tray.QueueLength(1));
            Assert.AreEqual(1, s.Events.Count);
            Assert.AreEqual(GameEventType.SpoolPlaced, s.Events[0].Type);
            Assert.AreEqual(1, s.Events[0].Column);
            Assert.AreEqual(0, s.Events[0].Slot);
            Assert.AreEqual(0, s.Events[0].Color);
        }

        [Test]
        public void TapIsRejectedWhenSlotsAreFull()
        {
            var s = Tutorial();
            s.Tap(0); s.Tap(1); s.Tap(2); s.Tap(0);
            Assert.AreEqual(-1, s.Tap(1));
            Assert.AreEqual(1, s.Events.Count);
            Assert.AreEqual(GameEventType.TapRejected, s.Events[0].Type);
            Assert.AreEqual(1, s.Events[0].Column);
        }

        [Test]
        public void HintPointsAtRedInTutorialAndIsNoneWhenSlotsAreFull()
        {
            var s = Tutorial();
            Assert.AreEqual(TutorialSetup.HintColumn, s.HintColumn());
            s.Tap(0); s.Tap(1); s.Tap(2); s.Tap(0);
            Assert.AreEqual(-1, s.HintColumn());
        }

        [Test]
        public void TickWindsPlacedSpoolWhileClimbIsPaused()
        {
            var s = Tutorial();
            s.Tap(1);
            int wound = 0;
            for (int i = 0; i < 10; i++)
            {
                s.Tick(0.1f);
                foreach (var e in s.Events) if (e.Type == GameEventType.Wound) wound++;
            }
            Assert.AreEqual(10, wound);
            Assert.AreEqual(2, s.Slots.At(0).Left);
            Assert.AreEqual(130f, s.Body.H, 1e-3f);
        }

        [Test]
        public void UnpausedClimbAdvancesHead()
        {
            var s = Tutorial();
            s.Climb.Paused = false;
            s.Tick(1f);
            Assert.Greater(s.Body.H, 141.5f);
        }

        [Test]
        public void ReachingTopLoses()
        {
            var s = Tutorial();
            s.Body.Advance(60f);
            Assert.IsTrue(s.ReachedTop());
            Assert.IsTrue(s.Lost());
            Assert.AreEqual(1f, s.Danger(), 1e-4f);
        }

        [Test]
        public void JamLoses()
        {
            var s = Tutorial();
            for (int i = 0; i < Slots.Count; i++) s.Slots.Place(new Spool(4, 10)); // tutorial'da açık yeşil yok
            for (int i = 0; i < 6; i++) s.Tick(0.5f);
            Assert.IsTrue(s.Jammed());
            Assert.IsTrue(s.Lost());
        }

        [Test]
        public void TickKeepsTailHiddenAndQueuesFull()
        {
            var s = new Session(7u, false);
            s.Climb.Paused = false;
            var rng = new Rng(3u);
            for (int i = 0; i < 900; i++)
            {
                if (i % 7 == 0) s.Tap(rng.Range(Tray.Columns));
                s.Tick(1f / 30f);
                if (s.Body.H > 190f) s.Body.Advance(-40f);
                Assert.LessOrEqual(s.Body.TailS(), Body.HiddenTail);
                for (int col = 0; col < Tray.Columns; col++) Assert.AreEqual(Tray.Depth, s.Tray.QueueLength(col));
            }
        }
    }
}
