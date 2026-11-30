namespace ConsoleLab1.Core;

public sealed record SemesterResult(int DaysPlayed, int TotalPleasure, bool Expelled)
{

    public double AveragePerDay => DaysPlayed == 0 ? 0 : (double)TotalPleasure / DaysPlayed;
}
