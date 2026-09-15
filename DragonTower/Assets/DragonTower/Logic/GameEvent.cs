namespace DragonTower.Logic
{
    public enum GameEventType { SpoolPlaced, TapRejected, Wound, SpoolDone }

    /// Session'ın ürettiği olay; görünüm bunları sırayla oynatır.
    public struct GameEvent
    {
        public GameEventType Type;
        public int Slot;
        public int Column;
        public int Color;
        public Wound Unit;

        public static GameEvent Placed(int column, int slot, int color)
        {
            return new GameEvent { Type = GameEventType.SpoolPlaced, Column = column, Slot = slot, Color = color };
        }

        public static GameEvent Rejected(int column)
        {
            return new GameEvent { Type = GameEventType.TapRejected, Column = column, Slot = -1, Color = -1 };
        }

        public static GameEvent WoundUnit(int slot, Wound unit)
        {
            return new GameEvent { Type = GameEventType.Wound, Slot = slot, Column = -1, Color = unit.Color, Unit = unit };
        }

        public static GameEvent Done(int slot, int color)
        {
            return new GameEvent { Type = GameEventType.SpoolDone, Slot = slot, Column = -1, Color = color };
        }
    }
}
