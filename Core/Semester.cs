using ConsoleLab1.Contracts;

namespace ConsoleLab1.Core;

public sealed class Semester
{
    public const int DefaultLength = 100;

    private readonly ISkipStrategy _strategy;
    private readonly IRandomSource _random;
    private readonly StudentHistory _history = new();

    private bool[] _askedYesterday = new bool[Subjects.Count];

    public Semester(IReadOnlyList<TeacherRule> rules, ISkipStrategy strategy, IRandomSource random, int? length = DefaultLength)
    {

        if (length.HasValue)
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length.Value);
        if (rules.Count != Subjects.Count || rules.Where((rule, i) => rule.Subject != (Subject)i).Any())
            throw new ArgumentException("Нужно ровно одно правило на предмет, в порядке enum Subject", nameof(rules));

        Rules = Array.AsReadOnly(rules.ToArray());
        _strategy = strategy;
        _random = random;
        Length = length;
    }

    public static Semester CreateRandom(ISkipStrategy strategy, IRandomSource random, int? length = DefaultLength) =>
        new(RuleGenerator.Generate(random), strategy, random, length);

    public IReadOnlyList<TeacherRule> Rules { get; }

    public int? Length { get; }

    public int DaysPlayed { get; private set; }
    public int TotalPleasure { get; private set; }
    public bool Expelled { get; private set; }

    public bool IsFinished => Expelled || (Length.HasValue && DaysPlayed >= Length.Value);
    public IReadOnlyStudentHistory History => _history;
    public SemesterResult Result => new(DaysPlayed, TotalPleasure, Expelled);

    public DayOutcome PlayDay()
    {
        if (IsFinished)
            throw new InvalidOperationException("Семестр уже закончился");

        var day = DaysPlayed + 1;

        var attended = _strategy.DecideDay(day, _history)?.ToArray() ?? [];
        if (attended.Length != Subjects.Count)
            throw new InvalidOperationException(
                $"Стратегия {_strategy.Name} вернула {attended.Length} решений вместо {Subjects.Count}");

        var asked = new bool[Subjects.Count];
        for (var i = 0; i < asked.Length; i++)
            asked[i] = Rules[i].Asks(_askedYesterday, _random);

        var skipped = 0;
        var caught = false;
        for (var i = 0; i < asked.Length; i++)
        {
            if (attended[i]) continue;
            skipped++;
            caught |= asked[i];
        }

        DaysPlayed = day;
        if (caught)
        {
            Expelled = true;
            TotalPleasure = 0;
        }
        else
        {

            TotalPleasure += skipped + 1;
        }

        _history.Record(day, attended, asked);
        _askedYesterday = asked.ToArray();
        return new DayOutcome(day, attended, asked, Expelled, TotalPleasure);
    }

    public SemesterResult PlayToEnd()
    {
        while (!IsFinished)
            PlayDay();
        return Result;
    }
}
