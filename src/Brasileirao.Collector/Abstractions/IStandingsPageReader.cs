using Brasileirao.Collector.Models;

namespace Brasileirao.Collector.Abstractions;

public interface IStandingsPageReader
{
    IReadOnlyList<StandingTableRow> Read(CancellationToken cancellationToken);
}
