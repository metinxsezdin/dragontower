using System.Collections.Generic;
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class SpoolFeederTests
    {
        static int[] Supply(Tray tray, Slots slots)
        {
            var supply = new int[Yarn.Colors];
            for (int i = 0; i < Slots.Count; i++) if (slots.At(i) != null) supply[slots.At(i).Color] += slots.At(i).Left;
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < tray.QueueLength(col); row++) supply[tray.At(col, row).Color] += tray.At(col, row).Left;
            return supply;
        }

        [Test]
        public void NextPicksLargestDeficitWithClampedCapacity()
        {
            var body = new Body(20f);
            body.Append(0, 30); // görünür kırmızı s 20–0 = 21 birim
            var spool = new SpoolFeeder(1u).Next(new Tray(), new Slots(), body);
            Assert.AreEqual(0, spool.Color);
            Assert.AreEqual(21, spool.Capacity);
            Assert.AreEqual(21, spool.Left);
        }

        [Test]
        public void NextCapsCapacityAtMax()
        {
            var body = new Body(60f);
            body.Append(2, 100);
            var spool = new SpoolFeeder(1u).Next(new Tray(), new Slots(), body);
            Assert.AreEqual(2, spool.Color);
            Assert.AreEqual(SpoolFeeder.MaxCapacity, spool.Capacity);
        }

        [Test]
        public void NextUsesMinCapacityWhenDemandIsCovered()
        {
            var body = new Body(20f);
            body.Append(0, 30);
            var slots = new Slots();
            slots.Place(new Spool(0, 24));
            var spool = new SpoolFeeder(3u).Next(new Tray(), slots, body);
            Assert.AreNotEqual(0, spool.Color);
            Assert.AreEqual(SpoolFeeder.MinCapacity, spool.Capacity);
        }

        [Test]
        public void FillTopsUpEveryQueue()
        {
            var body = new Body(140f);
            new BodyFeeder(9u).Fill(body);
            var tray = new Tray();
            new SpoolFeeder(9u).Fill(tray, new Slots(), body);
            for (int col = 0; col < Tray.Columns; col++) Assert.AreEqual(Tray.Depth, tray.QueueLength(col));
        }

        [Test]
        public void StarvedColorReplacesHiddenSpool()
        {
            var body = new Body(20f);
            body.Append(0, 10); // kırmızı s 20–11
            body.Append(1, 40); // turuncu s 10–0
            var tray = new Tray();
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.Depth; row++) tray.Push(col, new Spool(1, 10));
            new SpoolFeeder(2u).Fill(tray, new Slots(), body);

            int reds = 0;
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.Depth; row++)
                {
                    var s = tray.At(col, row);
                    if (s.Color != 0) continue;
                    reds++;
                    Assert.GreaterOrEqual(row, Tray.FirstHiddenRow, "görünür makara değiştirildi");
                    Assert.AreEqual(10, s.Capacity);
                }
            Assert.AreEqual(1, reds);
        }

        [Test]
        public void EveryDemandedColorKeepsSupplyOverTenThousandSteps()
        {
            var rng = new Rng(99u);
            var body = new Body(140f);
            var bodyFeeder = new BodyFeeder(3u);
            var tray = new Tray();
            var slots = new Slots();
            var feeder = new SpoolFeeder(5u);
            var events = new List<GameEvent>();
            var demand = new int[Yarn.Colors];
            bodyFeeder.Fill(body);
            feeder.Fill(tray, slots, body);

            for (int step = 0; step < 10000; step++)
            {
                int action = rng.Range(3);
                if (action == 0)
                {
                    body.Advance(rng.Range(4));
                    if (body.H > 190f) body.Advance(-60f);
                }
                else if (action == 1)
                {
                    if (slots.FreeSlot() >= 0) slots.Place(tray.Pop(rng.Range(Tray.Columns)));
                }
                else
                {
                    events.Clear();
                    slots.Tick(0.2f, body, events);
                    if (body.H < 60f) body.Advance(60f);
                }
                bodyFeeder.Fill(body);
                feeder.Fill(tray, slots, body);

                for (int col = 0; col < Tray.Columns; col++) Assert.AreEqual(Tray.Depth, tray.QueueLength(col));
                body.CountVisible(demand);
                var supply = Supply(tray, slots);
                for (int c = 0; c < Yarn.Colors; c++)
                    if (demand[c] > 0) Assert.Greater(supply[c], 0, "adım " + step + " renk " + c);
            }
        }
    }
}
