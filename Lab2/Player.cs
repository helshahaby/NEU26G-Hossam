public class Player : LevelElement, ICombatant
{
    public string Name => "Player";
    public int HP { get; set; } = 100;
    public Dice AttackDice { get; } = new Dice(2, 6, 2);
    public Dice DefenceDice { get; } = new Dice(2, 6, 0);

    public Player(int x, int y) : base(x, y)
    {
        Symbol = '@';
        Color = ConsoleColor.Yellow;
    }

    public void TryMove(int dx, int dy, LevelData level)
    {
        if (dx == 0 && dy == 0) return; // stand still

        int nx = X + dx, ny = Y + dy;
        var target = level.GetElementAt(nx, ny);

        if (target is Enemy enemy)
        {
            Combat.Fight(this, enemy);    // player attacks first
            if (enemy.HP <= 0)
            {
                Combat.Log.Add($"{enemy.Name} dies!");
                level.Remove(enemy);
            }
            return;
        }
        if (target != null) return; // wall

        X = nx;
        Y = ny;
    }
}
