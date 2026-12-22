public class Wall : LevelElement
{
    public bool Discovered { get; set; }

    public Wall(int x, int y) : base(x, y)
    {
        Symbol = '#';
        Color = ConsoleColor.Gray;
    }
}
