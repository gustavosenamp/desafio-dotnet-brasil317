using Brasileirao.Collector.Models;
using Brasileirao.Domain.Common;
using Brasileirao.Domain.Entities;

namespace Brasileirao.Collector.Abstractions;

public interface IStandingRowParser
{
    Result<Team> Parse(StandingTableRow row);
}
