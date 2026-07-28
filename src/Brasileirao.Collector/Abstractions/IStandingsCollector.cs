namespace Brasileirao.Collector.Abstractions;

public interface IStandingsCollector
{
    Task RunAsync(CancellationToken cancellationToken);
}
