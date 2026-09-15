namespace DragonTower.Logic
{
    /// Elle kurulmuş açılış. H = 140'ta açık pencereler j 15–25, 55–65, 95–105, 135–140.
    /// Kırmızı bölüm (j 54–67) ikinci pencereyi tamamen doldurur; orta sütunun ön makarası kırmızı → el onu gösterir.
    public static class TutorialSetup
    {
        public const int HintColumn = 1;

        /// Kafadan kuyruğa {renk, uzunluk} çiftleri; toplam 171 birim (kuyruk s = −30).
        static readonly int[] BodyPlan =
        {
            4, 12,  2, 8,  3, 22,  1, 12,  0, 14,  4, 12,
            3, 12,  1, 10, 2, 16,  4, 12,  3, 21,  0, 20,
        };

        /// Sütun başına sıra 0'dan 3'e {renk, kapasite} çiftleri.
        static readonly int[][] TrayPlan =
        {
            new[] { 2, 10,  3, 16,  0, 15,  1, 12 },
            new[] { 0, 12,  4, 14,  2, 18,  3, 10 },
            new[] { 1, 9,   3, 23,  4, 16,  0, 20 },
        };

        public static void Build(Body body, Tray tray)
        {
            for (int i = 0; i < BodyPlan.Length; i += 2) body.Append(BodyPlan[i], BodyPlan[i + 1]);
            for (int col = 0; col < Tray.Columns; col++)
                for (int i = 0; i < TrayPlan[col].Length; i += 2)
                    tray.Push(col, new Spool(TrayPlan[col][i], TrayPlan[col][i + 1]));
        }
    }
}
