using Brasileirao.Domain.Entities;

namespace Brasileirao.Application.Abstractions;

public interface ITeamRepository
{
    Task<Team?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Team>> GetByIdsForUpdateAsync(
        int firstId,
        int secondId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<Team>> GetAllAsync(CancellationToken cancellationToken);
    Task UpsertAsync(Team team, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
