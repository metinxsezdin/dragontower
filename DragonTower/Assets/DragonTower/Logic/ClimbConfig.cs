namespace DragonTower.Logic
{
    /// Başlangıç ayar değerleri; oynanarak ayarlanır.
    public sealed class ClimbConfig
    {
        public float StartSpeed = 2f;
        public float EndSpeed = 4f;
        public float RampSeconds = 45f;
        public float MinScale = 0.6f;
        public float MaxScale = 1.4f;
        /// Hedef eğri: bu saniyede kafa S_top − TargetGap'e varır.
        public float TargetSeconds = 40f;
        public float TargetGap = 5f;
        /// Ölçek değişim hızı (sn başına, normalize hata × bu değer).
        public float AdaptRate = 0.8f;
    }
}
