using System;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Tek makaranın görünümü. İplik hacmi (thread) doluluğa göre kalınlaşır.
    public sealed class SpoolView
    {
        public const float ThreadMinScale = 0.55f;

        public readonly Spool Spool;
        public readonly ModelSlot Slot;
        readonly Transform thread;
        Tw move;

        public bool Leaving { get; private set; }

        public SpoolView(Transform parent, Spool spool, Vector3 position)
        {
            Spool = spool;
            Slot = Placeholders.Spool(parent, spool.Color);
            Slot.transform.localPosition = position;
            thread = Slot.Part("thread");
            UpdateFill();
        }

        public Vector3 Position() { return Slot.transform.localPosition; }
        public Vector3 CapWorld() { return Slot.transform.TransformPoint(new Vector3(0f, Placeholders.SpoolCapY, 0f)); }
        public Vector3 CenterWorld() { return Slot.transform.TransformPoint(new Vector3(0f, Placeholders.SpoolCapY * 0.5f, 0f)); }
        public float ThreadScale() { return thread.localScale.x; }

        public void UpdateFill()
        {
            float fill = Spool.Capacity > 0 ? 1f - (float)Spool.Left / Spool.Capacity : 0f;
            float s = Mathf.Lerp(ThreadMinScale, 1f, fill);
            thread.localScale = new Vector3(s, 1f, s);
        }

        public void MoveTo(Vector3 target, float duration, float hop)
        {
            KillMove();
            var t = Slot.transform;
            Vector3 from = t.localPosition;
            move = Tween.Run(duration,
                k => t.localPosition = Vector3.Lerp(from, target, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * hop),
                null, Ease.InOut);
        }

        /// Reddedilen dokunma: yerinde sağa sola sallanır.
        public void Shake()
        {
            KillMove();
            var t = Slot.transform;
            Vector3 home = t.localPosition;
            move = Tween.Run(0.3f,
                k => t.localPosition = home + Vector3.right * (Mathf.Sin(k * Mathf.PI * 6f) * (1f - k) * 0.08f),
                () => t.localPosition = home, Ease.Linear);
        }

        /// Dolan makara: şişip yukarı süzülür, küçülür ve yok olur.
        public void Leave(Action done)
        {
            Leaving = true;
            KillMove();
            var t = Slot.transform;
            Vector3 from = t.localPosition;
            move = Tween.Run(0.35f, k =>
            {
                t.localPosition = from + Vector3.up * (k * 1.2f);
                t.localScale = Vector3.one * (Mathf.Lerp(1f, 0.1f, k) + 0.3f * Mathf.Sin(k * Mathf.PI));
            }, () =>
            {
                move = null;
                Destroy();
                if (done != null) done();
            }, Ease.In);
        }

        public void Destroy()
        {
            KillMove();
            if (Slot == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(Slot.gameObject);
            else UnityEngine.Object.DestroyImmediate(Slot.gameObject);
        }

        void KillMove()
        {
            if (move != null) move.Kill();
            move = null;
        }
    }
}
