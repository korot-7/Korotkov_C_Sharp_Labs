using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ConsoleLab1.Contracts;
using ConsoleLab1.Core;
using ConsoleLab1.Strategies;

namespace ConsoleLab1.HostApp;

public static class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var builder = Host.CreateApplicationBuilder(args);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);

        builder.Services.AddSingleton<IRandomSource>(_ => new SeededRandomSource(Random.Shared.Next()));
        builder.Services.AddSingleton<ISkipStrategy, BayesSkipStrategy>();
        builder.Services.AddSingleton(provider => Semester.CreateRandom(
            provider.GetRequiredService<ISkipStrategy>(),
            provider.GetRequiredService<IRandomSource>(), length: null));
        builder.Services.AddSingleton<ProgressPrinter>();
        builder.Services.AddHostedService<SimulationWorker>();
        builder.Services.AddHostedService<KeyboardWorker>();

        using var host = builder.Build();
        Console.WriteLine("Байесовская стратегия. Новый день каждые 5 секунд.");
        Console.WriteLine("Для остановки нажмите любую клавишу или Ctrl+C.");
        await host.RunAsync();
    }
}
