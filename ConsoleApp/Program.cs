using System.Text;
using ConsoleLab1.Core;
using ConsoleLab1.Strategies;

namespace ConsoleLab1.ConsoleApp;

public static class Program
{
    public static int Main(string[] args)
    {

        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            var options = CliOptions.Parse(args);
            if (options.ShowHelp)
                Console.WriteLine(CliOptions.Usage);
            else
                RunSingleSemester(options);
            return 0;
        }

        catch (Exception e) when (e is ArgumentException or FormatException or OverflowException)
        {
            Console.Error.WriteLine(e.Message);
            Console.Error.WriteLine();
            Console.Error.WriteLine(CliOptions.Usage);
            return 1;
        }
    }

    private static void RunSingleSemester(CliOptions options)
    {
        var strategy = new BayesSkipStrategy();
        var seed = options.Seed ?? Random.Shared.Next();
        var semester = Semester.CreateRandom(strategy, new SeededRandomSource(seed));

        Console.WriteLine($"Семестр: {semester.Length} дней, стратегия {strategy.Name}, seed {seed}");
        Console.WriteLine();
        if (!options.Quiet)
            SemesterPrinter.PrintDayTableHeader();

        while (!semester.IsFinished)
        {
            var day = semester.PlayDay();
            if (!options.Quiet)
                SemesterPrinter.PrintDay(day);
        }

        SemesterPrinter.PrintRules(semester.Rules);
        SemesterPrinter.PrintSummary(strategy.Name, semester.Result, semester.Length);
        Console.WriteLine();
        Console.WriteLine($"Повторить этот семестр: --seed {seed}");
    }
}
