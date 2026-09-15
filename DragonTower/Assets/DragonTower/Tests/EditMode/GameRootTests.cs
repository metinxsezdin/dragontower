using NUnit.Framework;
using DragonTower.Logic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DragonTower.Tests
{
    public class GameRootTests
    {
        const float Dt = 0.05f;
        GameObject go;
        GameRoot root;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            go = new GameObject("GameRoot");
            root = go.AddComponent<GameRoot>();
            root.Boot();
        }

        [TearDown]
        public void TearDown()
        {
            Tween.KillAll();
            if (root.Hud != null) Object.DestroyImmediate(root.Hud.Root);
            Object.DestroyImmediate(go);
#pragma warning disable 0618
            foreach (var es in Object.FindObjectsOfType<EventSystem>()) Object.DestroyImmediate(es.gameObject);
#pragma warning restore 0618
        }

        void Run(float seconds)
        {
            for (float t = 0f; t < seconds; t += Dt) root.Step(Dt);
        }

        [Test]
        public void BootStartsTutorialWithBannerHandAndLabels()
        {
            Assert.AreEqual(AdState.Tutorial, root.Flow.State);
            root.Step(Dt);
            Assert.IsTrue(root.Hud.BannerVisible);
            Assert.IsTrue(root.Hud.HandVisible);
            Assert.AreEqual(Tray.Columns * 2, root.Hud.VisibleLabels());
            Assert.IsTrue(root.Session.Climb.Paused);
        }

        [Test]
        public void TappingHintColumnStartsRoundAndWinds()
        {
            Assert.IsTrue(root.Tap(TutorialSetup.HintColumn));
            Assert.AreEqual(AdState.Playing, root.Flow.State);
            Assert.IsFalse(root.Session.Climb.Paused);
            Assert.IsFalse(root.Hud.BannerVisible);
            Assert.IsFalse(root.Hud.HandVisible);
            Run(0.75f);
            Assert.IsNotNull(root.TrayView.SlotView(0));
            Assert.Less(root.Session.Slots.At(0).Left, 12);
            Assert.AreEqual(Tray.Columns * 2 + 1, root.Hud.VisibleLabels());
        }

        [Test]
        public void IdleHintWaitsThreeSeconds()
        {
            root.Tap(TutorialSetup.HintColumn);
            Run(2.5f);
            Assert.IsFalse(root.Hud.HandVisible);
            Run(1f);
            Assert.AreEqual(root.Session.HintColumn() >= 0, root.Hud.HandVisible);
        }

        [Test]
        public void HintHandFollowsCurrentBestColumn()
        {
            root.Tap(TutorialSetup.HintColumn);
            Run(3.5f);
            if (root.Hud.HandVisible)
            {
                Run(1f);
                Assert.AreEqual(root.Session.HintColumn() >= 0, root.Hud.HandVisible);
            }
        }

        [Test]
        public void ReachingTopLosesThenRetryRebuildsSession()
        {
            root.Tap(TutorialSetup.HintColumn);
            root.Session.Body.Advance(61f); // tam 200'de aynı karedeki sarım kafayı tepenin altına indirebilir
            root.Step(Dt);
            Assert.AreEqual(AdState.Lost, root.Flow.State);
            Run(AdRules.OutroSeconds + 0.3f);
            Assert.AreEqual(AdState.RetryPrompt, root.Flow.State);
            Assert.IsTrue(root.Hud.RetryVisible);

            root.Retry();
            Assert.AreEqual(AdState.Playing, root.Flow.State);
            Assert.IsTrue(root.Flow.RetryUsed);
            Assert.AreEqual(140f, root.Session.Body.H, 1e-3f);
            Assert.IsFalse(root.Session.Climb.Paused);
        }

        [Test]
        public void JammedSlotsLose()
        {
            root.Flow.OnFirstMove();
            root.Session.Climb.Paused = true; // gövde kıpırdamasın: açık yeşil hiç oluşmasın
            for (int i = 0; i < Slots.Count; i++) root.Session.Slots.Place(new Spool(4, 10));
            root.TrayView.Sync();
            Run(3.3f);
            Assert.AreEqual(AdState.Lost, root.Flow.State);
        }

        [Test]
        public void SurvivingRoundWinsAndShowsEndCard()
        {
            root.Tap(TutorialSetup.HintColumn);
            for (int i = 0; i < 1200 && root.Flow.State == AdState.Playing; i++)
            {
                root.Session.Body.Advance(140f - root.Session.Body.H);
                root.Step(Dt);
            }
            Assert.AreEqual(AdState.Won, root.Flow.State);
            root.Step(Dt);
            Assert.AreEqual("0:00", root.Hud.TimerText);
            Run(AdRules.OutroSeconds + 0.3f);
            Assert.AreEqual(AdState.EndCard, root.Flow.State);
            Assert.IsTrue(root.Flow.Won);
            Assert.IsTrue(root.Hud.EndCardVisible);
            Assert.AreEqual(0, root.Hud.VisibleLabels());
        }

        [Test]
        public void HardCapShowsEndCardEvenWhenIdle()
        {
            Run(AdRules.HardCapSeconds + 0.5f);
            Assert.AreEqual(AdState.EndCard, root.Flow.State);
            Assert.IsFalse(root.Flow.Won);
        }
    }
}
