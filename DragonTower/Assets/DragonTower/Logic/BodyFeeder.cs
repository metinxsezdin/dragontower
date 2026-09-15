namespace DragonTower.Logic
{
    /// Kuyruğu kadraj dışında sonsuz besler.
    public sealed class BodyFeeder
    {
        public const int MinLength = 6;
        public const int MaxLength = 20;

        readonly Rng rng;

        public BodyFeeder(uint seed) { rng = new Rng(seed); }

        public void Fill(Body body)
        {
            while (body.TotalUnits == 0 || body.TailS() > Body.HiddenTail)
            {
                int last = body.LastColor();
                int color;
                if (last < 0)
                {
                    color = rng.Range(Yarn.Colors);
                }
                else
                {
                    color = rng.Range(Yarn.Colors - 1);
                    if (color >= last) color++;
                }
                body.Append(color, MinLength + rng.Range(MaxLength - MinLength + 1));
            }
        }
    }
}
