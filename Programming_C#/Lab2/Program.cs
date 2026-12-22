const double VisionRange = 5;

var level = new LevelData();
level.Load("Level1.txt");
var player = new Player(level.PlayerStartX, level.PlayerStartY);

Console.CursorVisible = false;
bool running = true;

while (running)
{
    // Discover walls within vision range
    foreach (var wall in level.Elements.OfType<Wall>())
        if (wall.DistanceTo(player) <= VisionRange) wall.Discovered = true;

    // Draw
    Console.Clear();
    foreach (var wall in level.Elements.OfType<Wall>().Where(w => w.Discovered)) wall.Draw();
    foreach (var enemy in level.Elements.OfType<Enemy>().Where(e => e.DistanceTo(player) <= VisionRange)) enemy.Draw();
    player.Draw();

    Console.SetCursorPosition(0, level.Height + 1);
    Console.WriteLine($"HP: {Math.Max(0, player.HP)}   (arrows/WASD = move, space = wait, Esc = quit)");
    foreach (var msg in Combat.Log.TakeLast(4)) Console.WriteLine(msg);
    Combat.Log.Clear();

    if (player.HP <= 0) break;

    // Player's turn
    var key = Console.ReadKey(true).Key;
    int dx = 0, dy = 0;
    switch (key)
    {
        case ConsoleKey.UpArrow: case ConsoleKey.W: dy = -1; break;
        case ConsoleKey.DownArrow: case ConsoleKey.S: dy = 1; break;
        case ConsoleKey.LeftArrow: case ConsoleKey.A: dx = -1; break;
        case ConsoleKey.RightArrow: case ConsoleKey.D: dx = 1; break;
        case ConsoleKey.Escape: running = false; break;
    }
    if (!running) break;
    player.TryMove(dx, dy, level);

    // Computer's turn (all enemies update, even unseen ones)
    foreach (var enemy in level.Elements.OfType<Enemy>().ToList())
    {
        enemy.Update(level, player);
        if (player.HP <= 0) break;
    }
}

if (player.HP <= 0)
{
    Console.SetCursorPosition(0, level.Height + 6);
    Console.WriteLine("GAME OVER");
}
Console.CursorVisible = true;
