using System.Collections.Generic;
using DragonTower.Logic;
using UnityEngine;

namespace DragonTower
{
    /// Tabla ve slot makaralarının görünümü. Olayları animasyona çevirir; Sync görünümü mantıkla eşitler
    /// (SpoolFeeder'ın gizli sıralarda yaptığı değişimler ve yeni itilen makaralar).
    public sealed class TrayView
    {
        public const float FlyDuration = 0.3f;
        public const float ShiftDuration = 0.2f;
        const float HitRadiusWorld = 0.32f;
        const float HitSlack = 1.3f;

        readonly Transform root;
        readonly Session session;
        readonly SpoolView[,] queue = new SpoolView[Tray.Columns, Tray.Depth];
        readonly SpoolView[] slots = new SpoolView[Slots.Count];
        readonly List<SpoolView> leaving = new List<SpoolView>(8);

        public TrayView(Transform parent, Session session)
        {
            root = Placeholders.Node(parent, "spools", Vector3.zero, Vector3.zero);
            this.session = session;
            Sync();
        }

        public SpoolView QueueView(int column, int row) { return queue[column, row]; }
        public SpoolView SlotView(int slot) { return slots[slot]; }
        public int LeavingCount() { return leaving.Count; }

        public void OnEvent(GameEvent e)
        {
            switch (e.Type)
            {
                case GameEventType.SpoolPlaced:
                    Placed(e.Column, e.Slot);
                    break;
                case GameEventType.TapRejected:
                    if (e.Column >= 0 && e.Column < Tray.Columns && queue[e.Column, 0] != null) queue[e.Column, 0].Shake();
                    break;
                case GameEventType.Wound:
                    if (slots[e.Slot] != null) slots[e.Slot].UpdateFill();
                    break;
                case GameEventType.SpoolDone:
                    Done(e.Slot);
                    break;
            }
        }

        void Placed(int column, int slot)
        {
            var view = queue[column, 0];
            for (int row = 0; row < Tray.Depth - 1; row++) queue[column, row] = queue[column, row + 1];
            queue[column, Tray.Depth - 1] = null;
            if (view != null)
            {
                slots[slot] = view;
                view.MoveTo(TrayLayout.Slot(slot), FlyDuration, 0.8f);
            }
            for (int row = 0; row < Tray.Depth; row++)
                if (queue[column, row] != null) queue[column, row].MoveTo(TrayLayout.Queue(column, row), ShiftDuration, 0f);
            Sync();
        }

        void Done(int slot)
        {
            var view = slots[slot];
            slots[slot] = null;
            if (view == null) return;
            leaving.Add(view);
            view.Leave(() => leaving.Remove(view));
        }

        public void Sync()
        {
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.Depth; row++)
                {
                    var logic = session.Tray.At(col, row);
                    var view = queue[col, row];
                    if (view != null && view.Spool == logic) continue;
                    if (view != null) view.Destroy();
                    queue[col, row] = logic == null ? null : new SpoolView(root, logic, TrayLayout.Queue(col, row));
                }
            for (int i = 0; i < Slots.Count; i++)
            {
                var logic = session.Slots.At(i);
                var view = slots[i];
                if (view != null && view.Spool == logic) continue;
                if (view != null) view.Destroy();
                slots[i] = logic == null ? null : new SpoolView(root, logic, TrayLayout.Slot(i));
            }
        }

        public void CollectVisible(List<SpoolView> into)
        {
            into.Clear();
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < Tray.FirstHiddenRow; row++)
                    if (queue[col, row] != null) into.Add(queue[col, row]);
            for (int i = 0; i < Slots.Count; i++) if (slots[i] != null) into.Add(slots[i]);
        }

        /// Ön sıradaki makaraların ekrana izdüşen dairesi; en yakın isabet.
        public int HitColumn(Camera cam, Vector2 screen)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            for (int col = 0; col < Tray.Columns; col++)
            {
                var view = queue[col, 0];
                if (view == null) continue;
                Vector3 center = view.CenterWorld();
                Vector2 c = cam.WorldToScreenPoint(center);
                Vector2 edge = cam.WorldToScreenPoint(center + cam.transform.right * HitRadiusWorld);
                float radius = (edge - c).magnitude * HitSlack;
                float d = (screen - c).magnitude;
                if (d <= radius && d < bestDistance)
                {
                    bestDistance = d;
                    best = col;
                }
            }
            return best;
        }
    }
}
