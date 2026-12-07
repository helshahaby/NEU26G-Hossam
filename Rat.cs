public class Rat : Enemy
{
    public Rat(int x, int y) : base(x, y)
    {
        Symbol = 'r';
        Color = ConsoleColor.Red;
        Name = "Rat";
        HP = 10;
        AttackDice = new Dice(1, 6, 3);
        DefenceDice = new Dice(1, 6, 1);
    }

    public override void Update(LevelData level, Player player)
    {
        var (dx, dy) = RandomDirection();
        TryMove(dx, dy, level, player);
    }
}
