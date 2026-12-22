public abstract class Enemy : LevelElement, ICombatant
{
    protected static readonly Random rng = new();
    private static readonly (int dx, int dy)[] Directions = { (0, -1), (0, 1), (-1, 0), (1, 0) };

    public string Name { get; protected set; } = "";
    public int HP { get; set; }
    public Dice AttackDice { get; protected set; } = null!;
    public Dice DefenceDice { get; protected set; } = null!;

    protected Enemy(int x, int y) : base(x, y) { }

    public abstract void Update(LevelData level, Player player);

    protected static (int dx, int dy) RandomDirection() => Directions[rng.Next(Directions.Length)];

    protected void TryMove(int dx, int dy, LevelData level, Player player)
    {
        int nx = X + dx, ny = Y + dy;

        if (player.X == nx && player.Y == ny)
        {
            Combat.Fight(this, player);   // enemy attacks first
            return;
        }
        if (level.GetElementAt(nx, ny) != null) return; // wall or other enemy

        X = nx;
        Y = ny;
    }
}
