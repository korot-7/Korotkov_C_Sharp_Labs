using ConsoleLab1.Core;

namespace ConsoleLab1.HostApp;

public sealed class ProgressPrinter
{
    public void Print(SemesterResult result)
    {
        Console.WriteLine($"День {result.DaysPlayed}: удовольствие {result.TotalPleasure}, " +
                          $"среднее в день {result.AveragePerDay:F2}");
        if (result.Expelled)
            Console.WriteLine("Студент вылетел. Удовольствие обнулено. Программа останавливается.");
    }
}
