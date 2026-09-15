using UnityEngine;

namespace DragonTower
{
    /// Slot barı ve tabla yerleşimi (dünya uzayı). Sütunlar kameraya doğru uzar: sıra 0 slot barının hemen önünde,
    /// her sıra bir öncekinden aşağıda ve kameraya daha yakın; sıra 2–3 tabla kutusunun içinde gizli.
    /// Sayılar başlangıç değeri; Task 14'te referans kareyle karşılaştırmalı çekimde ayarlanır.
    public static class TrayLayout
    {
        public const float SlotSpacing = 0.78f;
        public static readonly Vector3 SlotBarCenter = new Vector3(0f, 0.55f, -3.4f);
        public const float ColumnSpacing = 0.9f;
        public static readonly Vector3 FrontRowCenter = new Vector3(0f, 0.05f, -4.2f);
        public static readonly Vector3 RowStep = new Vector3(0f, -0.28f, -0.62f);

        /// Slottaki makaranın taban noktası (minderin üstü).
        public static Vector3 Slot(int slot)
        {
            return SlotBarCenter + Vector3.right * ((slot - 1.5f) * SlotSpacing);
        }

        /// Kuyruktaki makaranın taban noktası.
        public static Vector3 Queue(int column, int row)
        {
            return FrontRowCenter + Vector3.right * ((column - 1) * ColumnSpacing) + RowStep * row;
        }
    }
}
