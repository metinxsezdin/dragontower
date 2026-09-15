using System;

namespace DragonTower.Logic
{
    /// Kafanın sürekli tırmanması ve uyarlanır zorluk: kafa hedef eğrinin altındaysa hız artar, üstündeyse azalır.
    public sealed class Climb
    {
        readonly ClimbConfig cfg;

        public bool Paused;
        public float Elapsed { get; private set; }
        public float Scale { get; private set; }

        public Climb(ClimbConfig config)
        {
            cfg = config;
            Scale = 1f;
        }

        static float StartHead() { return Helix.TopS - Helix.StartGap; }
        static float Clamp01(float v) { return Math.Max(0f, Math.Min(1f, v)); }

        public float BaseSpeed()
        {
            return cfg.StartSpeed + (cfg.EndSpeed - cfg.StartSpeed) * Clamp01(Elapsed / cfg.RampSeconds);
        }

        public float Speed() { return BaseSpeed() * Scale; }

        public float TargetHead()
        {
            float h0 = StartHead();
            return h0 + (Helix.TopS - cfg.TargetGap - h0) * Clamp01(Elapsed / cfg.TargetSeconds);
        }

        public void Tick(float dt, Body body)
        {
            if (Paused || dt <= 0f) return;
            Elapsed += dt;
            float error = (TargetHead() - body.H) / Helix.StartGap;
            Scale = Math.Max(cfg.MinScale, Math.Min(cfg.MaxScale, Scale + error * cfg.AdaptRate * dt));
            body.Advance(Speed() * dt);
        }

        public float Danger(Body body)
        {
            float h0 = StartHead();
            return Clamp01((body.H - h0) / (Helix.TopS - h0));
        }

        public bool Lost(Body body) { return body.H >= Helix.TopS; }
    }
}
