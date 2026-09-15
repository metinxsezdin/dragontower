using System.Collections.Generic;
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class SlotsTests
    {
        // H = 85: kırmızı j0–29 (s 85–56), sonra mavi. Açık kırmızı s 85–75.
        static Body RedFront()
        {
            var body = new Body(85f);
            body.Append(0, 30);
            body.Append(3, 200);
            return body;
        }

        [Test]
        public void PlaceFillsLeftmostFreeSlotAndRejectsWhenFull()
        {
            var slots = new Slots();
            for (int i = 0; i < Slots.Count; i++) Assert.AreEqual(i, slots.Place(new Spool(0, 8)));
            Assert.AreEqual(-1, slots.FreeSlot());
            Assert.AreEqual(-1, slots.Place(new Spool(1, 8)));
        }

        [Test]
        public void WindsTenUnitsPerSecond()
        {
            var body = RedFront();
            var slots = new Slots();
            var spool = new Spool(0, 12);
            slots.Place(spool);
            var events = new List<GameEvent>();
            slots.Tick(0.5f, body, events);
            Assert.AreEqual(7, spool.Left);
            Assert.AreEqual(80f, body.H, 1e-4f);
            Assert.AreEqual(5, events.Count);
            foreach (var e in events)
            {
                Assert.AreEqual(GameEventType.Wound, e.Type);
                Assert.AreEqual(0, e.Slot);
                Assert.AreEqual(0, e.Unit.Color);
            }
        }

        [Test]
        public void FullSpoolLeavesAndFreesSlot()
        {
            var body = RedFront();
            var slots = new Slots();
            slots.Place(new Spool(0, 3));
            var events = new List<GameEvent>();
            slots.Tick(1f, body, events);
            Assert.AreEqual(4, events.Count);
            Assert.AreEqual(GameEventType.SpoolDone, events[3].Type);
            Assert.AreEqual(0, events[3].Slot);
            Assert.IsNull(slots.At(0));
            Assert.AreEqual(0, slots.FreeSlot());
        }

        [Test]
        public void LeftSlotWindsFirstWhenCompeting()
        {
            var body = new Body(80f);
            body.Append(0, 1); // tek açık kırmızı birim s 80
            body.Append(3, 300);
            var slots = new Slots();
            var left = new Spool(0, 5);
            var right = new Spool(0, 5);
            slots.Place(left);
            slots.Place(right);
            var events = new List<GameEvent>();
            slots.Tick(0.15f, body, events);
            Assert.AreEqual(1, events.Count);
            Assert.AreEqual(0, events[0].Slot);
            Assert.AreEqual(4, left.Left);
            Assert.AreEqual(5, right.Left);
        }

        [Test]
        public void SpoolWaitsWhenNoOpenUnit()
        {
            var body = RedFront();
            var slots = new Slots();
            var green = new Spool(4, 10); // RedFront'ta yeşil yok (mavi s 45–35'te açık)
            slots.Place(green);
            var events = new List<GameEvent>();
            for (int i = 0; i < 10; i++) slots.Tick(0.15f, body, events);
            Assert.AreEqual(0, events.Count);
            Assert.AreEqual(10, green.Left);
            Assert.AreEqual(0f, slots.JamTimer, 1e-4f); // boş slot var: tıkanma sayılmaz
        }

        [Test]
        public void FourWaitingSpoolsJamAfterThreeSeconds()
        {
            var body = RedFront();
            var slots = new Slots();
            for (int i = 0; i < Slots.Count; i++) slots.Place(new Spool(4, 10));
            var events = new List<GameEvent>();
            for (int i = 0; i < 5; i++) slots.Tick(0.5f, body, events);
            Assert.IsFalse(slots.Jammed());
            slots.Tick(0.5f, body, events);
            Assert.IsTrue(slots.Jammed());
        }

        [Test]
        public void WindingKeepsJamTimerAtZero()
        {
            var body = RedFront();
            var slots = new Slots();
            for (int i = 0; i < 3; i++) slots.Place(new Spool(4, 10));
            slots.Place(new Spool(0, 24));
            var events = new List<GameEvent>();
            // Kafa sabit: RedFront'ta en fazla 11 birim sarılabilir; 10 tick × 0.1 sn = 10 sarım.
            for (int i = 0; i < 10; i++)
            {
                slots.Tick(0.1f, body, events);
                Assert.AreEqual(0f, slots.JamTimer, 1e-4f);
            }
        }
    }
}
