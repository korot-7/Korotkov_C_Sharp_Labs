using ConsoleLab1.Core;

namespace ConsoleLab1.ConsoleApp;

internal static class SemesterPrinter
{
    public static void PrintDayTableHeader()
    {
        Console.WriteLine("Обозначения: . был, не спросили   ! был, спросили   - прогулял   X прогулял, а спросили (вылет)");
        Console.WriteLine();

        var subjects = string.Join(" ", Subjects.All.Select(subject => subject.ShortName()));
        Console.WriteLine($"День | {subjects} | прогулы | итого");
    }

    public static void PrintDay(DayOutcome day)
    {

        var cells = string.Join(" ", Subjects.All.Select(s => $"{Cell(day.Attended[(int)s], day.Asked[(int)s]),2}"));
        var line = $"{day.Day,4} | {cells} | {day.Skipped,7} | {day.TotalPleasure,5}";

        if (day.Expelled)
        {
            var caughtOn = Subjects.All.Where(day.CaughtSkipping).Select(s => s.RussianName());
            line += $"  <- ВЫЛЕТ: спросили на прогулянной паре ({string.Join(", ", caughtOn)})";
        }

        Console.WriteLine(line);
    }

    public static void PrintRules(IReadOnlyList<TeacherRule> rules)
    {
        Console.WriteLine();
        Console.WriteLine("Правила преподавателей (студент их не знал):");
        foreach (var rule in rules)
            Console.WriteLine($"  {rule.Subject.RussianName(),-22} {rule.Describe()}");
    }

    public static void PrintSummary(string strategyName, SemesterResult result, int length)
    {
        Console.WriteLine();
        Console.WriteLine($"Итог семестра (стратегия {strategyName}):");
        Console.WriteLine($"  Прожито дней:        {result.DaysPlayed} из {length}");
        Console.WriteLine($"  Общее удовольствие:  {result.TotalPleasure}");
        Console.WriteLine($"  Среднее в день:      {result.AveragePerDay:F2}");
        Console.WriteLine(result.Expelled
            ? $"  Результат:           вылетел на {result.DaysPlayed}-й день, всё удовольствие обнулилось"
            : "  Результат:           дожил до конца семестра");
    }

    private static char Cell(bool attended, bool asked) => (attended, asked) switch
    {
        (true, false) => '.',
        (true, true) => '!',
        (false, false) => '-',
        (false, true) => 'X',
    };
}
