using System;
using UnityEngine;

namespace DragonTower
{
    /// Dokunma → sütun. UnityEngine.Input (Playworks yeni Input System'i desteklemiyor); dokunma fareye çevrilir.
    public sealed class TrayInput
    {
        readonly TrayView tray;
        readonly Camera cam;

        public bool Locked;
        public event Action<int> Tapped;
        public event Action Touched;

        public TrayInput(TrayView tray, Camera cam)
        {
            this.tray = tray;
            this.cam = cam;
        }

        public void Tick()
        {
            if (!Input.GetMouseButtonDown(0)) return;
            if (Touched != null) Touched();
            if (Locked) return;
            int column = tray.HitColumn(cam, Input.mousePosition);
            if (column >= 0 && Tapped != null) Tapped(column);
        }
    }
}
