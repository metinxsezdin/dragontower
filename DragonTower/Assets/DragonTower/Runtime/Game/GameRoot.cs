using System.Collections.Generic;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Tek zaman kaynağı: oturum, görünümler, reklam akışı ve Playworks çağrıları. Sahnede yalnızca bu ve Key ışığı var.
    public sealed class GameRoot : MonoBehaviour
    {
        public const uint Seed = 20260915u;
        const float HintDelay = 3f;
        const float HintRecheckSeconds = 0.5f;
        const float WinSeconds = 2f;
        const float WinSinkUnits = 170f;
        const float ClimbSeconds = 0.9f;
        const float RoarSeconds = 0.8f;

        public AdFlow Flow { get; private set; }
        public Session Session { get; private set; }
        public World World { get; private set; }
        public DragonBodyView BodyView { get; private set; }
        public TrayView TrayView { get; private set; }
        public Hud Hud { get; private set; }

        TrayInput input;
        ThreadFx thread;
        DragonHeadRig headRig;
        readonly List<SpoolView> labelViews = new List<SpoolView>(12);
        float hintIdle;
        float hintRecheck;
        int hintColumn = -1;
        bool booted, paused;

        void Start() { Boot(); }
        void Update() { Step(Time.unscaledDeltaTime); }

        void OnDestroy()
        {
            PlayworksBridge.Paused -= OnPaused;
            PlayworksBridge.Resumed -= OnResumed;
        }

        public void Boot()
        {
            if (booted) return;
            booted = true;
            PlayworksBridge.Hook();
            PlayworksBridge.Paused += OnPaused;
            PlayworksBridge.Resumed += OnResumed;
            Flow = new AdFlow();
            Flow.Changed += OnState;
            BuildSession();
            Flow.Start();
        }

        void OnPaused() { paused = true; }
        void OnResumed() { paused = false; }

        void BuildSession()
        {
            Tween.KillAll();
            if (World != null) Kill(World.Root.gameObject);
            if (Hud != null) Kill(Hud.Root);

            World = WorldBuilder.Build(transform);
            Session = new Session(Seed, true);
            BodyView = new DragonBodyView(World.Root, World.Head);
            BodyView.SetBody(Session.Body);
            BodyView.Tick(0f);
            headRig = new DragonHeadRig(World.Head);
            TrayView = new TrayView(World.Root, Session);
            thread = new ThreadFx(World.Root, World.Camera);
            input = new TrayInput(TrayView, World.Camera);
            input.Tapped += OnTapped;
            input.Touched += OnTouched;
            Hud = new Hud(World.Camera);
            Hud.SetTimer(AdRules.RoundSeconds);
            Hud.SetDanger(0f);
            hintIdle = 0f;
            hintRecheck = 0f;
            hintColumn = -1;
        }

        /// rawDt: kırpılmamış gerçek süre (reklam saati). Simülasyon 0.05 sn ile kırpılır.
        public void Step(float rawDt)
        {
            if (!booted || paused) return;
            float dt = Mathf.Min(rawDt, 0.05f);
            Tween.Step(dt);
            if (Live())
            {
                Session.Tick(dt);
                PlayEvents();
            }
            Flow.Tick(rawDt, Session.Lost());
            BodyView.Tick(dt);
            thread.Tick(dt);
            input.Tick();
            if (Live() || Flow.State == AdState.Won) Hud.SetTimer(Flow.RoundLeft);
            Hud.SetDanger(Session.Danger());
            UpdateLabels();
            UpdateHint(dt);
            Hud.Tick(rawDt);
        }

        public bool Tap(int column)
        {
            if (!Live()) return false;
            int slot = Session.Tap(column);
            PlayEvents();
            ResetHint();
            if (slot < 0) return false;
            if (Flow.State == AdState.Tutorial) Flow.OnFirstMove();
            return true;
        }

        public void Retry()
        {
            if (Flow.State != AdState.RetryPrompt) return;
            if (!AdRules.CanRetry(Flow.AdElapsed, Flow.RetryUsed))
            {
                Flow.AcceptRetry(); // pencere kapandı: AdFlow end card'a geçer
                return;
            }
            BuildSession();
            Flow.AcceptRetry();
        }

        bool Live() { return Flow.State == AdState.Tutorial || Flow.State == AdState.Playing; }

        void OnTapped(int column) { Tap(column); }
        void OnTouched() { if (Live()) ResetHint(); }

        void PlayEvents()
        {
            var events = Session.Events;
            for (int i = 0; i < events.Count; i++)
            {
                var e = events[i];
                if (e.Type == GameEventType.Wound)
                {
                    BodyView.OnWound(e.Unit);
                    var target = TrayView.SlotView(e.Slot);
                    if (target != null)
                    {
                        float s = e.Unit.S;
                        thread.Spawn(HelixGeometry.Point(s) + HelixGeometry.Outward(s) * HelixGeometry.TubeRadius, target.CapWorld(), e.Color);
                    }
                }
                TrayView.OnEvent(e);
            }
            // SpoolFeeder gizli sıralarda makara değiştirmiş olabilir.
            TrayView.Sync();
        }

        void UpdateLabels()
        {
            Hud.BeginLabels();
            if (!Hud.EndCardVisible)
            {
                TrayView.CollectVisible(labelViews);
                for (int i = 0; i < labelViews.Count; i++) Hud.AddLabel(labelViews[i].CapWorld(), labelViews[i].Spool.Left);
            }
            Hud.EndLabels();
        }

        /// Tutorial'da el hemen kırmızı makarayı gösterir; oyunda 3 sn dokunma yoksa Session.HintColumn.
        void UpdateHint(float dt)
        {
            if (!Live()) return;
            bool tutorial = Flow.State == AdState.Tutorial;
            if (hintColumn >= 0)
            {
                // Oynanışta ipucu sütunu 0.5 sn'de bir denetlenir: rengin açık birimi kalmadıysa el yeni sütuna geçer.
                if (!tutorial)
                {
                    hintRecheck += dt;
                    if (hintRecheck >= HintRecheckSeconds)
                    {
                        hintRecheck = 0f;
                        if (Session.HintColumn() != hintColumn)
                        {
                            ResetHint();
                            hintIdle = HintDelay;
                            return;
                        }
                    }
                }
                var view = TrayView.QueueView(hintColumn, 0);
                if (view == null) { ResetHint(); return; }
                Hud.UpdateHand(ScreenOf(view));
                return;
            }
            if (!tutorial)
            {
                hintIdle += dt;
                if (hintIdle < HintDelay) return;
            }
            hintColumn = tutorial ? TutorialSetup.HintColumn : Session.HintColumn();
            if (hintColumn >= 0) Hud.ShowHand(ScreenOf(TrayView.QueueView(hintColumn, 0)));
        }

        Vector2 ScreenOf(SpoolView view) { return World.Camera.WorldToScreenPoint(view.CenterWorld()); }

        void ResetHint()
        {
            hintIdle = 0f;
            hintRecheck = 0f;
            hintColumn = -1;
            if (Hud != null) Hud.HideHand();
        }

        void OnState(AdState state)
        {
            switch (state)
            {
                case AdState.Tutorial:
                    input.Locked = false;
                    Hud.ShowBanner("TAP A SPOOL!");
                    break;
                case AdState.Playing:
                    Session.Climb.Paused = false;
                    input.Locked = false;
                    Hud.HideBanner();
                    ResetHint();
                    break;
                case AdState.Won:
                    input.Locked = true;
                    ResetHint();
                    PlayWin();
                    break;
                case AdState.Lost:
                    input.Locked = true;
                    ResetHint();
                    PlayLose();
                    break;
                case AdState.RetryPrompt:
                    Hud.ShowRetry(Retry);
                    break;
                case AdState.EndCard:
                    input.Locked = true;
                    ResetHint();
                    Hud.ShowEndCard(Flow.Won, PlayworksBridge.InstallFullGame);
                    PlayworksBridge.GameEnded();
                    break;
            }
        }

        /// Zafer: gövde incelip hızla aşağı kayar, kapak parlar.
        void PlayWin()
        {
            var body = BodyView;
            var tower = World.Tower;
            Tween.Run(WinSeconds, k =>
            {
                body.Sink = WinSinkUnits * k;
                body.Thickness = Mathf.Lerp(1f, 0.35f, k);
                tower.SetGlow(Mathf.Sin(Mathf.Min(1f, k * 1.5f) * Mathf.PI * 0.5f));
            }, null, Ease.In);
        }

        /// Tepe: kafa kapağın üstüne kıvrılıp kükrer. Tıkanma: slot barı titrer, kafa yerinde kükrer.
        void PlayLose()
        {
            if (Session.ReachedTop())
            {
                BodyView.HeadLocked = true;
                var rig = headRig;
                rig.ClimbOnto(new Vector3(0f, TowerView.CapTopY() + 0.35f, -0.4f), ClimbSeconds, () => rig.Roar(RoarSeconds));
                return;
            }
            headRig.Roar(RoarSeconds);
            var bar = World.SlotBar;
            Vector3 home = bar.localPosition;
            Tween.Run(0.5f, k => bar.localPosition = home + Vector3.right * (Mathf.Sin(k * Mathf.PI * 8f) * (1f - k) * 0.06f),
                () => bar.localPosition = home, Ease.Linear);
        }

        static void Kill(Object obj)
        {
            if (obj == null) return;
            if (Application.isPlaying) Destroy(obj);
            else DestroyImmediate(obj);
        }
    }
}
