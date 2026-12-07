public interface ICombatant
{
    string Name { get; }
    int HP { get; set; }
    Dice AttackDice { get; }
    Dice DefenceDice { get; }
}

public static class Combat
{
    public static List<string> Log { get; } = new();

    private static void Attack(ICombatant attacker, ICombatant defender)
    {
        int atk = attacker.AttackDice.Throw();
        int def = defender.DefenceDice.Throw();
        int dmg = Math.Max(0, atk - def);
        defender.HP -= dmg;
        Log.Add($"{attacker.Name} attacks {defender.Name}: {attacker.AttackDice}={atk} vs {defender.DefenceDice}={def} -> {dmg} dmg (HP {Math.Max(0, defender.HP)})");
    }

    // First attacks, and if the defender survives it counter-attacks.
    public static void Fight(ICombatant first, ICombatant second)
    {
        Attack(first, second);
        if (second.HP > 0)
            Attack(second, first);
    }
}
