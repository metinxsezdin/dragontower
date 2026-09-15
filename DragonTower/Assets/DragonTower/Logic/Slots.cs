using System.Collections.Generic;

namespace DragonTower.Logic
{
    /// Slot barı. Her makaranın sarım bütçesi ayrıdır; açık birim yoksa makara bekler ve bütçesi sıfırlanır.
    /// Aynı tick'te önce soldaki slot sarar.
    public sealed class Slots
    {
        public const int Count = 4;
        public const float WindRate = 10f;
        public const float JamSeconds = 3f;

        readonly Spool[] spools = new Spool[Count];
        readonly float[] budget = new float[Count];

        public float JamTimer { get; private set; }

        public Spool At(int slot) { return spools[slot]; }

        public int FreeSlot()
        {
            for (int i = 0; i < Count; i++) if (spools[i] == null) return i;
            return -1;
        }

        public int Place(Spool spool)
        {
            int slot = FreeSlot();
            if (slot < 0) return -1;
            spools[slot] = spool;
            budget[slot] = 0f;
            return slot;
        }

        public bool Jammed() { return JamTimer >= JamSeconds; }

        public void Tick(float dt, Body body, List<GameEvent> events)
        {
            bool wound = false, free = false;
            for (int i = 0; i < Count; i++)
            {
                var spool = spools[i];
                if (spool == null) { free = true; continue; }
                budget[i] += WindRate * dt;
                while (budget[i] >= 1f)
                {
                    Wound unit;
                    if (!body.WindOne(spool.Color, out unit)) { budget[i] = 0f; break; }
                    budget[i] -= 1f;
                    spool.Left--;
                    wound = true;
                    events.Add(GameEvent.WoundUnit(i, unit));
                    if (spool.Left > 0) continue;
                    events.Add(GameEvent.Done(i, spool.Color));
                    spools[i] = null;
                    budget[i] = 0f;
                    break;
                }
            }
            // Sarım 10 birim/sn: çalışan bir makara en geç 0.1 sn'de sayacı sıfırlar.
            JamTimer = wound || free ? 0f : JamTimer + dt;
        }
    }
}
