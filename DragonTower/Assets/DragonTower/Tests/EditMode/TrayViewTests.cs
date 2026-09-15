using System.Collections.Generic;
using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower.Tests
{
    public class TrayViewTests
    {
        Transform root;
        Session session;
        TrayView tray;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            root = Objects.Create("test_root").transform;
            session = new Session(1u, true);
            tray = new TrayView(root, session);
        }

        [TearDown] public void TearDown() { Tween.KillAll(); Object.DestroyImmediate(root.gameObject); }

        void Play()
        {
            foreach (var e in session.Events) tray.OnEvent(e);
        }

        static void AssertNear(Vector3 expected, Vector3 actual)
        {
            Assert.Less((expected - actual).magnitude, 1e-3f, expected + " != " + actual);
        }

        [Test]
        public void BuildsAViewForEveryQueuedSpool()
        {
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.Depth; row++)
                {
                    var view = tray.QueueView(col, row);
                    Assert.IsNotNull(view);
                    Assert.AreSame(session.Tray.At(col, row), view.Spool);
                    AssertNear(TrayLayout.Queue(col, row), view.Position());
                }
            for (int i = 0; i < Slots.Count; i++) Assert.IsNull(tray.SlotView(i));
        }

        [Test]
        public void PlacedSpoolFliesToSlotAndQueueShiftsForward()
        {
            session.Tap(1);
            Play();
            Tween.Step(1f);
            Assert.AreSame(session.Slots.At(0), tray.SlotView(0).Spool);
            AssertNear(TrayLayout.Slot(0), tray.SlotView(0).Position());
            for (int row = 0; row < Tray.Depth; row++)
            {
                Assert.AreSame(session.Tray.At(1, row), tray.QueueView(1, row).Spool);
                AssertNear(TrayLayout.Queue(1, row), tray.QueueView(1, row).Position());
            }
        }

        [Test]
        public void WindingGrowsThreadOnSlotSpool()
        {
            session.Tap(1);
            Play();
            session.Tick(0.5f);
            Play();
            var view = tray.SlotView(0);
            float fill = 1f - (float)view.Spool.Left / view.Spool.Capacity;
            Assert.AreEqual(Mathf.Lerp(SpoolView.ThreadMinScale, 1f, fill), view.ThreadScale(), 1e-4f);
            Assert.Greater(view.ThreadScale(), SpoolView.ThreadMinScale);
        }

        [Test]
        public void FinishedSpoolLeavesAndIsDestroyed()
        {
            session.Slots.Place(new Spool(0, 2));
            tray.Sync();
            Assert.IsNotNull(tray.SlotView(0));
            session.Tick(0.3f);
            Play();
            Assert.IsNull(tray.SlotView(0));
            Assert.AreEqual(1, tray.LeavingCount());
            Tween.Step(1f);
            Assert.AreEqual(0, tray.LeavingCount());
        }

        [Test]
        public void RejectedTapShakesFrontSpoolAndReturnsHome()
        {
            session.Tap(0); Play();
            session.Tap(1); Play();
            session.Tap(2); Play();
            session.Tap(0); Play();
            Tween.Step(1f);
            session.Tap(2);
            Play();
            Tween.Step(0.025f);
            Assert.Greater((tray.QueueView(2, 0).Position() - TrayLayout.Queue(2, 0)).magnitude, 0.01f, "sallanmıyor");
            Tween.Step(1f);
            AssertNear(TrayLayout.Queue(2, 0), tray.QueueView(2, 0).Position());
        }

        [Test]
        public void SyncRebuildsViewWhenLogicSpoolIsReplaced()
        {
            var replacement = new Spool(4, 8);
            session.Tray.Replace(0, 3, replacement);
            tray.Sync();
            Assert.AreSame(replacement, tray.QueueView(0, 3).Spool);
        }

        [Test]
        public void CollectVisibleSkipsHiddenRows()
        {
            session.Tap(1);
            Play();
            var list = new List<SpoolView>();
            tray.CollectVisible(list);
            Assert.AreEqual(Tray.Columns * 2 + 1, list.Count);
        }

        [Test]
        public void HitColumnFindsFrontSpoolOnScreen()
        {
            var cam = Objects.Create("cam").AddComponent<Camera>();
            cam.transform.SetParent(root, false);
            cam.fieldOfView = WorldBuilder.CameraFov;
            cam.transform.position = WorldBuilder.CameraPosition;
            cam.transform.LookAt(WorldBuilder.CameraTarget);
            for (int col = 0; col < Tray.Columns; col++)
            {
                Vector2 screen = cam.WorldToScreenPoint(tray.QueueView(col, 0).CenterWorld());
                Assert.AreEqual(col, tray.HitColumn(cam, screen));
            }
            Vector2 tower = cam.WorldToScreenPoint(new Vector3(0f, 5f, 0f));
            Assert.AreEqual(-1, tray.HitColumn(cam, tower));
        }
    }
}
