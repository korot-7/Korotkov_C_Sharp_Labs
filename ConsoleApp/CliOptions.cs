namespace ConsoleLab1.ConsoleApp;

internal sealed record CliOptions(int? Seed, bool Quiet, bool ShowHelp)
{

    public const string Usage = """
        Использование: dotnet run -- [параметры]

          --seed <число>    зерно генератора: один seed — один и тот же семестр
          --quiet           не печатать дневник по дням
          --help            эта справка
        """;

    public static CliOptions Parse(string[] args)
    {
        int? seed = null;
        var quiet = false;
        var help = false;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--seed":
                    seed = int.Parse(ValueAfter(args, ref i));
                    break;
                case "--quiet":
                    quiet = true;
                    break;
                case "--help" or "-h":
                    help = true;
                    break;
                default:
                    throw new ArgumentException($"Неизвестный параметр: {args[i]}");
            }
        }

        return new CliOptions(seed, quiet, help);
    }

    private static string ValueAfter(string[] args, ref int i) =>
        i + 1 < args.Length ? args[++i] : throw new ArgumentException($"После {args[i]} нужно значение");
}
