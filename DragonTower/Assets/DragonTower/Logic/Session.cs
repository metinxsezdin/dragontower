using System.Collections.Generic;

namespace DragonTower.Logic
{
    /// Tek oyun turu. Tick sırası: Climb → Slots (WindOne) → BodyFeeder → SpoolFeeder.
    /// Her değiştirici çağrı (Tap, Tick) Events'i temizler ve kendi olaylarını yazar.
    public sealed class Session
    {
        public readonly Body Body;
        public readonly Tray Tray;
        public readonly Slots Slots;
        public readonly Climb Climb;
        public readonly List<GameEvent> Events = new List<GameEvent>(32);

        readonly BodyFeeder bodyFeeder;
        readonly SpoolFeeder spoolFeeder;
        readonly int[] open = new int[Yarn.Colors];

        public Session(uint seed, bool tutorialLayout)
        {
            Body = new Body(Helix.TopS - Helix.StartGap);
            Tray = new Tray();
            Slots = new Slots();
            Climb = new Climb(new ClimbConfig());
            Climb.Paused = true; // AdFlow Playing'e geçince GameRoot açar
            bodyFeeder = new BodyFeeder(seed);
            spoolFeeder = new SpoolFeeder(seed ^ 0x5BD1E995u);
            if (tutorialLayout) TutorialSetup.Build(Body, Tray);
            bodyFeeder.Fill(Body);
            spoolFeeder.Fill(Tray, Slots, Body);
        }

        public int Tap(int column)
        {
            Events.Clear();
            if (column < 0 || column >= Tray.Columns || Tray.Front(column) == null || Slots.FreeSlot() < 0)
            {
                Events.Add(GameEvent.Rejected(column));
                return -1;
            }
            var spool = Tray.Pop(column);
            int slot = Slots.Place(spool);
            Events.Add(GameEvent.Placed(column, slot, spool.Color));
            spoolFeeder.Fill(Tray, Slots, Body);
            return slot;
        }

        public void Tick(float dt)
        {
            Events.Clear();
            Climb.Tick(dt, Body);
            Slots.Tick(dt, Body, Events);
            bodyFeeder.Fill(Body);
            spoolFeeder.Fill(Tray, Slots, Body);
        }

        public bool ReachedTop() { return Climb.Lost(Body); }
        public bool Jammed() { return Slots.Jammed(); }
        public bool Lost() { return ReachedTop() || Jammed(); }
        public float Danger() { return Climb.Danger(Body); }

        /// Boş slot varken, ön makaraları arasında açık birimi en çok olan rengin sütunu (eşitlikte soldaki).
        public int HintColumn()
        {
            if (Slots.FreeSlot() < 0) return -1;
            Body.CountOpen(open);
            int best = -1, bestCount = 0;
            for (int col = 0; col < Tray.Columns; col++)
            {
                var spool = Tray.Front(col);
                if (spool == null) continue;
                if (open[spool.Color] > bestCount)
                {
                    bestCount = open[spool.Color];
                    best = col;
                }
            }
            return best;
        }
    }
}
