public class Snake : Enemy
{
    public Snake(int x, int y) : base(x, y)
    {
        Symbol = 's';
        Color = ConsoleColor.Green;
        Name = "Snake";
        HP = 25;
        AttackDice = new Dice(3, 4, 2);
        DefenceDice = new Dice(1, 8, 5);
    }

    public override void Update(LevelData level, Player player)
    {
        if (DistanceTo(player) > 2) return; // stands still

        int dx = Math.Sign(X - player.X);
        int dy = Math.Sign(Y - player.Y);

        // Flee along the axis with the largest gap first, then the other axis.
        var options = Math.Abs(X - player.X) >= Math.Abs(Y - player.Y)
            ? new[] { (dx, 0), (0, dy) }
            : new[] { (0, dy), (dx, 0) };

        foreach (var (mx, my) in options)
        {
            if (mx == 0 && my == 0) continue;
            if (level.GetElementAt(X + mx, Y + my) == null && !(player.X == X + mx && player.Y == Y + my))
            {
                TryMove(mx, my, level, player);
                return;
            }
        }
    }
}
