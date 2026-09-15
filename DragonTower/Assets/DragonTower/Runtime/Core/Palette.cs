using UnityEngine;

namespace DragonTower
{
    /// Referans kareden örneklenmiş renkler (sRGB Color32).
    public static class Palette
    {
        /// İplik renkleri; indeks = mantıktaki renk (Yarn.Colors = 5).
        public static readonly Color[] Yarn =
        {
            new Color32(0xE8, 0x3A, 0x3A, 0xFF), // 0 kırmızı
            new Color32(0xF5, 0xA6, 0x23, 0xFF), // 1 turuncu-sarı
            new Color32(0x2B, 0xC8, 0xB8, 0xFF), // 2 turkuaz
            new Color32(0x2F, 0x6D, 0xE0, 0xFF), // 3 mavi
            new Color32(0x45, 0xB8, 0x3F, 0xFF), // 4 yeşil
        };

        public static readonly Color Background = new Color32(0x3A, 0x2A, 0x8A, 0xFF);
        public static readonly Color BackgroundGlyph = new Color32(0x45, 0x34, 0x9B, 0xFF);
        public static readonly Color Tower = new Color32(0x5B, 0x44, 0xB0, 0xFF);
        public static readonly Color TowerDark = new Color32(0x48, 0x35, 0x92, 0xFF);
        public static readonly Color Dragon = new Color32(0xF0, 0x7A, 0x2A, 0xFF);
        public static readonly Color Horn = new Color32(0xF2, 0xE2, 0xC0, 0xFF);
        public static readonly Color Gold = new Color32(0xE9, 0xB4, 0x3A, 0xFF);
        public static readonly Color Cushion = new Color32(0xC6, 0x34, 0x3A, 0xFF);
        public static readonly Color Wood = new Color32(0x7A, 0x4A, 0x2A, 0xFF);
        public static readonly Color SpoolCap = new Color32(0xF6, 0xEE, 0xE6, 0xFF);
        public static readonly Color UiCream = new Color32(0xF6, 0xEE, 0xE6, 0xFF);
        public static readonly Color UiBrown = new Color32(0x5A, 0x33, 0x36, 0xFF);
        public static readonly Color DangerLow = new Color32(0xFF, 0xA2, 0x1F, 0xFF);
        public static readonly Color DangerHigh = new Color32(0xF0, 0x3E, 0x32, 0xFF);
    }
}
