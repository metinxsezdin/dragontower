using System.Collections.Generic;

namespace DragonTower.Logic
{
    /// Ejderha gövdesi: kafadan kuyruğa bölümler. Kafadan j. birimin konumu s = H − j.
    public sealed class Body
    {
        /// Kuyruk ucu her zaman bu konumun altında kalır (BodyFeeder).
        public const float HiddenTail = -20f;
        /// Açı eşitliği toleransı (derece): eşitlikte s'si büyük olan birim seçilir.
        const float TieDegrees = 1e-3f;

        readonly List<Segment> segments = new List<Segment>(32);

        public float H { get; private set; }
        public int TotalUnits { get; private set; }

        public Body(float head) { H = head; }

        public int SegmentCount() { return segments.Count; }
        public Segment SegmentAt(int index) { return segments[index]; }
        public int LastColor() { return segments.Count == 0 ? -1 : segments[segments.Count - 1].Color; }
        public float TailS() { return H - (TotalUnits - 1); }

        public void Append(int color, int length)
        {
            if (length <= 0) return;
            if (segments.Count > 0 && segments[segments.Count - 1].Color == color)
                segments[segments.Count - 1].Length += length;
            else
                segments.Add(new Segment(color, length));
            TotalUnits += length;
        }

        public void Advance(float units) { H += units; }

        public int ColorAt(int j)
        {
            if (j < 0) return -1;
            for (int k = 0; k < segments.Count; k++)
            {
                if (j < segments[k].Length) return segments[k].Color;
                j -= segments[k].Length;
            }
            return -1;
        }

        public void CountVisible(int[] perColor) { Count(perColor, false); }
        public void CountOpen(int[] perColor) { Count(perColor, true); }

        void Count(int[] perColor, bool openOnly)
        {
            for (int c = 0; c < perColor.Length; c++) perColor[c] = 0;
            int j = 0;
            for (int k = 0; k < segments.Count; k++)
            {
                var seg = segments[k];
                for (int u = 0; u < seg.Length; u++, j++)
                {
                    float s = H - j;
                    if (s < 0f) return;
                    if (openOnly && !Helix.IsOpen(s)) continue;
                    perColor[seg.Color]++;
                }
            }
        }

        /// O renkteki açık birimlerden kamera yönüne en yakın olanı siler; kafa tarafı 1 birim geri kayar.
        public bool WindOne(int color, out Wound wound)
        {
            wound = new Wound();
            int bestJ = -1, bestSeg = -1;
            float bestOffset = float.MaxValue;
            int j = 0;
            bool below = false;
            for (int k = 0; k < segments.Count && !below; k++)
            {
                var seg = segments[k];
                for (int u = 0; u < seg.Length; u++, j++)
                {
                    float s = H - j;
                    if (s < 0f) { below = true; break; }
                    if (seg.Color != color) continue;
                    float offset = Helix.FacingOffset(s);
                    if (offset > Helix.WindowDegrees) continue;
                    // j artarken s azalır: eşitlikte ilk bulunan (s'si büyük) kalır.
                    if (offset < bestOffset - TieDegrees)
                    {
                        bestOffset = offset;
                        bestJ = j;
                        bestSeg = k;
                    }
                }
            }
            if (bestJ < 0) return false;

            wound.J = bestJ;
            wound.S = H - bestJ;
            wound.Color = color;
            RemoveUnit(bestSeg);
            H -= 1f;
            return true;
        }

        void RemoveUnit(int k)
        {
            segments[k].Length--;
            TotalUnits--;
            if (segments[k].Length > 0) return;
            segments.RemoveAt(k);
            // Boşalan bölümün iki komşusu aynı renkse tek bölüm olur.
            if (k > 0 && k < segments.Count && segments[k - 1].Color == segments[k].Color)
            {
                segments[k - 1].Length += segments[k].Length;
                segments.RemoveAt(k);
            }
        }
    }
}
