namespace DragonTower.Logic
{
    /// Rampa helisi mantık birimleriyle. s = 0 tabla örtme çizgisi ve kameraya bakan yön (açı 0°).
    public static class Helix
    {
        public const int UnitsPerTurn = 40;
        public const float WindowDegrees = 50f;
        public const float TopS = 200f;
        public const float StartGap = 60f;

        /// 0–360. 360/40 = 9 tam sayı: yarım birimler float'ta tam çıkar.
        public static float AngleDegrees(float s)
        {
            float m = s % UnitsPerTurn;
            if (m < 0f) m += UnitsPerTurn;
            return m * (360f / UnitsPerTurn);
        }

        /// Kamera yönüne açısal uzaklık, 0–180.
        public static float FacingOffset(float s)
        {
            float a = AngleDegrees(s);
            return a > 180f ? 360f - a : a;
        }

        public static bool IsOpen(float s)
        {
            return s >= 0f && FacingOffset(s) <= WindowDegrees;
        }
    }
}
