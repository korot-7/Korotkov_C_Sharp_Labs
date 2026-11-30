namespace ConsoleLab1.Core;

public sealed class SeededRandomSource(int seed) : IRandomSource
{

    private readonly Random _random = new(seed);

    public int Seed => seed;

    public int Next(int maxExclusive) => _random.Next(maxExclusive);

    public bool NextBool() => _random.Next(2) == 1;
}
