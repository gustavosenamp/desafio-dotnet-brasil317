using Brasileirao.Application.DTOs;

namespace Brasileirao.Application.Abstractions;

public interface IStandingsService
{
    Task<IReadOnlyList<StandingDto>> GetAsync(
        CancellationToken cancellationToken);
}
