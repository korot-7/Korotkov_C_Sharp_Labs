using ConsoleLab1.Contracts;

namespace ConsoleLab1.Core;

public sealed class StudentHistory : IReadOnlyStudentHistory
{

    private readonly Dictionary<int, (bool[] Attended, bool?[] Asked)> _days = new();

    public int DaysRecorded => _days.Count;

    public void Record(int day, IReadOnlyList<bool> attended, IReadOnlyList<bool> asked)
    {
        var known = new bool?[Subjects.Count];
        for (var i = 0; i < known.Length; i++)
            known[i] = attended[i] ? asked[i] : null;

        _days.Add(day, (attended.ToArray(), known));
    }

    public bool Attended(int day, Subject subject) =>
        _days.TryGetValue(day, out var entry) && entry.Attended[(int)subject];

    public bool? WasAsked(int day, Subject subject) =>
        _days.TryGetValue(day, out var entry) ? entry.Asked[(int)subject] : null;
}
