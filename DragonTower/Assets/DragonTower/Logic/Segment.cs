namespace DragonTower.Logic
{
    /// Gövdenin tek renkli bölümü.
    public sealed class Segment
    {
        public readonly int Color;
        public int Length;

        public Segment(int color, int length)
        {
            Color = color;
            Length = length;
        }
    }
}
