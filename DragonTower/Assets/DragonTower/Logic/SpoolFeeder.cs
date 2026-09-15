namespace DragonTower.Logic
{
    /// Talep (gövdede s ≥ 0 birimler) ile arzı (slot + tabla kalan kapasiteleri) dengeler.
    /// Garanti: Fill sonrası talebi olan her rengin arzı > 0.
    public sealed class SpoolFeeder
    {
        public const int MinCapacity = 8;
        public const int MaxCapacity = 24;

        readonly Rng rng;
        readonly int[] demand = new int[Yarn.Colors];
        readonly int[] supply = new int[Yarn.Colors];

        public SpoolFeeder(uint seed) { rng = new Rng(seed); }

        public void Fill(Tray tray, Slots slots, Body body)
        {
            for (int col = 0; col < Tray.Columns; col++)
                while (tray.QueueLength(col) < Tray.Depth)
                    tray.Push(col, Next(tray, slots, body));
            EnsureEveryColor(tray, slots, body);
        }

        public Spool Next(Tray tray, Slots slots, Body body)
        {
            Measure(tray, slots, body);
            int start = rng.Range(Yarn.Colors);
            int best = start, bestGap = int.MinValue;
            for (int i = 0; i < Yarn.Colors; i++)
            {
                int c = (start + i) % Yarn.Colors;
                int gap = demand[c] - supply[c];
                if (gap > bestGap) { bestGap = gap; best = c; }
            }
            return new Spool(best, ClampCapacity(bestGap));
        }

        /// Arzsız kalan renk için gizli sıradaki bir makarayı değiştirir. Gizli 6 makara arzsız renk
        /// dışındaki en fazla 4 renge dağıldığından, değişince arzsız kalmayacak bir aday hep vardır.
        void EnsureEveryColor(Tray tray, Slots slots, Body body)
        {
            for (int c = 0; c < Yarn.Colors; c++)
            {
                Measure(tray, slots, body);
                if (demand[c] == 0 || supply[c] > 0) continue;

                int bestCol = -1, bestRow = -1, bestSurplus = int.MinValue;
                for (int col = 0; col < Tray.Columns; col++)
                    for (int row = Tray.FirstHiddenRow; row < tray.QueueLength(col); row++)
                    {
                        var s = tray.At(col, row);
                        if (demand[s.Color] > 0 && supply[s.Color] - s.Left <= 0) continue;
                        int surplus = supply[s.Color] - demand[s.Color];
                        if (surplus > bestSurplus) { bestSurplus = surplus; bestCol = col; bestRow = row; }
                    }
                if (bestCol >= 0) tray.Replace(bestCol, bestRow, new Spool(c, ClampCapacity(demand[c])));
            }
        }

        void Measure(Tray tray, Slots slots, Body body)
        {
            body.CountVisible(demand);
            for (int c = 0; c < Yarn.Colors; c++) supply[c] = 0;
            for (int i = 0; i < Slots.Count; i++)
            {
                var s = slots.At(i);
                if (s != null) supply[s.Color] += s.Left;
            }
            for (int col = 0; col < Tray.Columns; col++)
                for (int row = 0; row < tray.QueueLength(col); row++)
                {
                    var s = tray.At(col, row);
                    supply[s.Color] += s.Left;
                }
        }

        static int ClampCapacity(int gap)
        {
            return gap < MinCapacity ? MinCapacity : (gap > MaxCapacity ? MaxCapacity : gap);
        }
    }
}
