public class Dice
{
    private static readonly Random rng = new();
    private readonly int numberOfDice, sidesPerDice, modifier;

    public Dice(int numberOfDice, int sidesPerDice, int modifier)
    {
        this.numberOfDice = numberOfDice;
        this.sidesPerDice = sidesPerDice;
        this.modifier = modifier;
    }

    public int Throw()
    {
        int sum = modifier;
        for (int i = 0; i < numberOfDice; i++)
            sum += rng.Next(1, sidesPerDice + 1);
        return sum;
    }

    public override string ToString() =>
        $"{numberOfDice}d{sidesPerDice}{(modifier >= 0 ? "+" : "-")}{Math.Abs(modifier)}";
}
