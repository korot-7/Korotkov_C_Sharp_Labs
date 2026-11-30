using ConsoleLab1.Contracts;

namespace ConsoleLab1.Core;

public sealed record DayOutcome(
    int Day,
    IReadOnlyList<bool> Attended,
    IReadOnlyList<bool> Asked,
    bool Expelled,
    int TotalPleasure)
{

    public int Skipped => Attended.Count(attended => !attended);

    public bool CaughtSkipping(Subject subject) => !Attended[(int)subject] && Asked[(int)subject];
}
