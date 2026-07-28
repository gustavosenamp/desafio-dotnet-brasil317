using Brasileirao.Application.Abstractions;
using Brasileirao.Domain.Entities;
using Brasileirao.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Brasileirao.Infrastructure.Repositories;

internal sealed class TeamRepository(BrasileiraoDbContext context) : ITeamRepository
{
    public Task<Team?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        context.Teams.SingleOrDefaultAsync(team => team.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Team>> GetByIdsForUpdateAsync(
        int firstId,
        int secondId,
        CancellationToken cancellationToken)
    {
        var lowerId = Math.Min(firstId, secondId);
        var higherId = Math.Max(firstId, secondId);

        return await context.Teams
            .FromSqlInterpolated($"""
                SELECT *
                FROM teams
                WHERE id IN ({lowerId}, {higherId})
                ORDER BY id
                FOR UPDATE
                """)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Team>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Teams.AsNoTracking().ToListAsync(cancellationToken);

    public async Task UpsertAsync(Team team, CancellationToken cancellationToken)
    {
        var alreadyExists = await context.Teams
            .AnyAsync(existing => existing.Name == team.Name, cancellationToken);

        if (!alreadyExists)
            await context.Teams.AddAsync(team, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}
