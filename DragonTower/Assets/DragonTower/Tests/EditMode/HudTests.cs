using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DragonTower.Tests
{
    public class HudTests
    {
        GameObject camGo;
        Hud hud;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            camGo = Objects.Create("cam");
            var cam = camGo.AddComponent<Camera>();
            cam.transform.position = WorldBuilder.CameraPosition;
            cam.transform.LookAt(WorldBuilder.CameraTarget);
            hud = new Hud(cam);
        }

        [TearDown]
        public void TearDown()
        {
            Tween.KillAll();
            Object.DestroyImmediate(hud.Root);
            Object.DestroyImmediate(camGo);
#pragma warning disable 0618
            foreach (var es in Object.FindObjectsOfType<EventSystem>()) Object.DestroyImmediate(es.gameObject);
#pragma warning restore 0618
        }

        [Test]
        public void FormatsTimeRoundingUp()
        {
            Assert.AreEqual("0:45", Hud.FormatTime(45f));
            Assert.AreEqual("0:45", Hud.FormatTime(44.2f));
            Assert.AreEqual("0:10", Hud.FormatTime(9.5f));
            Assert.AreEqual("0:00", Hud.FormatTime(0f));
            hud.SetTimer(12.3f);
            Assert.AreEqual("0:13", hud.TimerText);
        }

        [Test]
        public void DangerIsClamped()
        {
            hud.SetDanger(1.5f);
            Assert.AreEqual(1f, hud.DangerFill, 1e-4f);
            hud.SetDanger(-1f);
            Assert.AreEqual(0f, hud.DangerFill, 1e-4f);
        }

        [Test]
        public void LabelsAreReusedAndExtrasHidden()
        {
            hud.BeginLabels();
            hud.AddLabel(new Vector3(0f, 0.5f, -4f), 9);
            hud.AddLabel(new Vector3(0.9f, 0.5f, -4f), 12);
            hud.AddLabel(new Vector3(-0.9f, 0.5f, -4f), 23);
            hud.EndLabels();
            Assert.AreEqual(3, hud.VisibleLabels());
            Assert.AreEqual("12", hud.LabelText(1));

            hud.BeginLabels();
            hud.AddLabel(Vector3.zero, 5);
            hud.EndLabels();
            Assert.AreEqual(1, hud.VisibleLabels());
            Assert.AreEqual("5", hud.LabelText(0));
        }

        [Test]
        public void BannerAndHandToggle()
        {
            hud.ShowBanner("TAP A SPOOL!");
            Assert.IsTrue(hud.BannerVisible);
            hud.HideBanner();
            Assert.IsFalse(hud.BannerVisible);

            hud.ShowHand(new Vector2(100f, 200f));
            Assert.IsTrue(hud.HandVisible);
            hud.Tick(0.1f);
            hud.HideHand();
            Assert.IsFalse(hud.HandVisible);
        }

        [Test]
        public void RetryButtonHidesPromptAndCallsBack()
        {
            bool called = false;
            hud.ShowRetry(() => called = true);
            Assert.IsTrue(hud.RetryVisible);
            hud.RetryButton().onClick.Invoke();
            Assert.IsTrue(called);
            Assert.IsFalse(hud.RetryVisible);
        }

        [Test]
        public void EndCardHidesPromptsAndWiresCta()
        {
            bool cta = false;
            hud.ShowHand(Vector2.zero);
            hud.ShowBanner("TAP A SPOOL!");
            hud.ShowEndCard(true, () => cta = true);
            Assert.IsTrue(hud.EndCardVisible);
            Assert.IsFalse(hud.HandVisible);
            Assert.IsFalse(hud.BannerVisible);
            Assert.AreEqual("THE TOWER HOLDS!", hud.EndSubtitle());
            hud.CtaButton().onClick.Invoke();
            Assert.IsTrue(cta);

            hud.ShowEndCard(false, () => { });
            Assert.AreEqual("SO CLOSE!", hud.EndSubtitle());
        }
    }
}
