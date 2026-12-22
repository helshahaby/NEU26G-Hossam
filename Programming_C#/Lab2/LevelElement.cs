public abstract class LevelElement
{
    public int X { get; set; }
    public int Y { get; set; }
    public char Symbol { get; protected set; }
    public ConsoleColor Color { get; protected set; }

    protected LevelElement(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Draw()
    {
        Console.SetCursorPosition(X, Y);
        Console.ForegroundColor = Color;
        Console.Write(Symbol);
        Console.ResetColor();
    }

    public double DistanceTo(LevelElement other)
    {
        int dx = X - other.X, dy = Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
