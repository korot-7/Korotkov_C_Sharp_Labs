using Microsoft.Extensions.Hosting;
using ConsoleLab1.Core;

namespace ConsoleLab1.HostApp;

public sealed class SimulationWorker(
    Semester semester,
    ProgressPrinter printer,
    IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                stoppingToken.ThrowIfCancellationRequested();
                semester.PlayDay();
                printer.Print(semester.Result);
                if (semester.Expelled)
                {
                    lifetime.StopApplication();
                    return;
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {

        }
    }
}
