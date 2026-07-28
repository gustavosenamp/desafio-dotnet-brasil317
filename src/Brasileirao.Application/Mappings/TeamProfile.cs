using AutoMapper;
using Brasileirao.Application.DTOs;
using Brasileirao.Domain.Entities;

namespace Brasileirao.Application.Mappings;

public sealed class TeamProfile : Profile
{
    public TeamProfile()
    {
        CreateMap<Team, StandingDto>()
            .ForMember(destination => destination.TeamId,
                options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Team,
                options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.GoalDifference,
                options => options.MapFrom(source => source.GoalsFor - source.GoalsAgainst))
            .ForMember(destination => destination.Position,
                options => options.Ignore());
    }
}
