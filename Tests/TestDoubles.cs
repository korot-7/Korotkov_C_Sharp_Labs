using ConsoleLab1.Contracts;
using ConsoleLab1.Core;

namespace ConsoleLab1.Tests;

internal sealed class ScriptedRandom : IRandomSource
{
    private readonly Queue<int> _numbers;
    private readonly Queue<bool> _coins;
    public int Calls { get; private set; }

    public ScriptedRandom(int[]? numbers = null, bool[]? coins = null)
    {
        _numbers = new Queue<int>(numbers ?? []);
        _coins = new Queue<bool>(coins ?? []);
    }

    public int Next(int maxExclusive)
    {
        Calls++;
        var value = _numbers.Dequeue();
        if (value < 0 || value >= maxExclusive)
            throw new InvalidOperationException("Заданное число вне диапазона");
        return value;
    }

    public bool NextBool()
    {
        Calls++;
        return _coins.Dequeue();
    }
}

internal sealed class ScriptedStrategy(Func<int, IReadOnlyStudentHistory, bool[]> decide) : ISkipStrategy
{
    public string Name => "Scripted";
    public int Calls { get; private set; }

    public bool[] DecideDay(int day, IReadOnlyStudentHistory history)
    {
        Calls++;
        return decide(day, history);
    }
}

internal static class TestData
{
    public static bool[] All(bool value) => Enumerable.Repeat(value, 6).ToArray();
    public static TeacherRule[] RandomRules() => Subjects.All.Select(TeacherRule.Random).ToArray();
    public static TeacherRule[] SilentRules() => Subjects.All.Select(s => TeacherRule.Echo(s, s)).ToArray();

    public static StudentHistory History(int days, Func<int, bool[]> asked)
    {
        var history = new StudentHistory();
        for (var day = 1; day <= days; day++)
            history.Record(day, All(true), asked(day));
        return history;
    }
}

internal sealed class AttendAllStrategy : ISkipStrategy
{
    public string Name => "AttendAll";

    public bool[] DecideDay(int day, IReadOnlyStudentHistory history) => TestData.All(true);
}
