using UnityEngine;

namespace DragonTower
{
    /// Döşenebilir örgü deseni: her hücrede aşağıda birleşen iki eğik ilmek bacağı (V).
    /// Komşu hücreler de örneklenir: hücre sınırında dikiş olmaz. DtArt dokuları bundan üretir.
    public static class KnitPattern
    {
        public const int Size = 256;
        public const int Stitches = 4;

        public static float Height(float x, float y)
        {
            float cell = (float)Size / Stitches;
            float cx = Mathf.Floor(x / cell), cy = Mathf.Floor(y / cell);
            float h = 0f;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    float u = (x - (cx + dx + 0.5f) * cell) / cell;
                    float v = (y - (cy + dy + 0.5f) * cell) / cell;
                    h = Mathf.Max(h, Mathf.Max(Leg(u + 0.2f, v, 1f), Leg(u - 0.2f, v, -1f)));
                }
            return h;
        }

        /// Elips bacak; side = +1 sol bacak (üstü sola yatık), −1 sağ bacak.
        static float Leg(float u, float v, float side)
        {
            const float c = 0.883f, s = 0.469f; // 28°
            float lu = c * u + side * s * v;
            float lv = -side * s * u + c * v;
            float e = lu * lu / (0.19f * 0.19f) + lv * lv / (0.46f * 0.46f);
            return e >= 1f ? 0f : Mathf.Sqrt(1f - e);
        }
    }
}
