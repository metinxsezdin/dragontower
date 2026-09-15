namespace DragonTower.Logic
{
    /// İplik makarası. Left: üstündeki sayı (kalan kapasite).
    public sealed class Spool
    {
        public readonly int Color;
        public readonly int Capacity;
        public int Left;

        public Spool(int color, int capacity)
        {
            Color = color;
            Capacity = capacity;
            Left = capacity;
        }
    }
}
