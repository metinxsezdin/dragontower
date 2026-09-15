using System.Collections.Generic;

namespace DragonTower.Logic
{
    /// 3 sütun kuyruğu. Sıra 0 dokunulabilir, sıra 1 görünür, sıra 2–3 tablanın içinde gizli.
    public sealed class Tray
    {
        public const int Columns = 3;
        public const int Depth = 4;
        public const int FirstHiddenRow = 2;

        readonly List<Spool>[] queues;

        public Tray()
        {
            queues = new List<Spool>[Columns];
            for (int c = 0; c < Columns; c++) queues[c] = new List<Spool>(Depth + 1);
        }

        public int QueueLength(int column) { return queues[column].Count; }

        public Spool At(int column, int row)
        {
            var q = queues[column];
            return row >= 0 && row < q.Count ? q[row] : null;
        }

        public Spool Front(int column) { return At(column, 0); }

        public void Push(int column, Spool spool) { queues[column].Add(spool); }

        public Spool Pop(int column)
        {
            var q = queues[column];
            if (q.Count == 0) return null;
            var spool = q[0];
            q.RemoveAt(0);
            return spool;
        }

        public void Replace(int column, int row, Spool spool) { queues[column][row] = spool; }
    }
}
