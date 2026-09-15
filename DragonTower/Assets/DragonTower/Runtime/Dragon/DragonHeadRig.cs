using System;
using UnityEngine;

namespace DragonTower
{
    /// Kafa animasyonları; yalnızca ModelSlot düğüm adlarına (jaw) bağlı.
    public sealed class DragonHeadRig
    {
        const float JawOpenDegrees = 35f;

        readonly ModelSlot slot;
        readonly Transform jaw;
        Tw roar;

        public DragonHeadRig(ModelSlot slot)
        {
            this.slot = slot;
            jaw = slot.Part("jaw");
        }

        public float JawAngle()
        {
            if (jaw == null) return 0f;
            float x = jaw.localEulerAngles.x;
            return x > 180f ? x - 360f : x;
        }

        public void Roar(float duration)
        {
            if (jaw == null) return;
            if (roar != null) roar.Kill();
            roar = Tween.Run(duration,
                k => jaw.localEulerAngles = new Vector3(Mathf.Sin(k * Mathf.PI) * JawOpenDegrees, 0f, 0f),
                () => jaw.localEulerAngles = Vector3.zero, Ease.Linear);
        }

        /// Kafayı kavisli yolla hedefe taşır ve kameraya çevirir (tepeye kıvrılma outrosu).
        public void ClimbOnto(Vector3 target, float duration, Action done)
        {
            var t = slot.transform;
            Vector3 from = t.localPosition;
            Quaternion fromRot = t.localRotation;
            Quaternion toRot = Quaternion.LookRotation(new Vector3(0f, -0.35f, -1f), Vector3.up);
            Tween.Run(duration, k =>
            {
                t.localPosition = Vector3.Lerp(from, target, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 0.6f);
                t.localRotation = Quaternion.Slerp(fromRot, toRot, k);
            }, done, Ease.InOut);
        }
    }
}
