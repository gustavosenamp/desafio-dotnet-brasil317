using AutoMapper;
using Brasileirao.Application.Abstractions;
using Brasileirao.Application.DTOs;

namespace Brasileirao.Application.Services;

public sealed class StandingsService(ITeamRepository teams, IMapper mapper) : IStandingsService
{
    public async Task<IReadOnlyList<StandingDto>> GetAsync(CancellationToken cancellationToken)
    {
        var ordered = (await teams.GetAllAsync(cancellationToken))
            .OrderByDescending(x => x.Points)
            .ThenByDescending(x => x.Wins)
            .ThenByDescending(x => x.GoalsFor - x.GoalsAgainst)
            .ThenByDescending(x => x.GoalsFor)
            .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return ordered.Select((team, index) =>
        {
            var dto = mapper.Map<StandingDto>(team);
            dto.Position = index + 1;
            return dto;
        }).ToList();
    }
}
