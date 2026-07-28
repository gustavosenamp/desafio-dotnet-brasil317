using AutoMapper;
using Brasileirao.Application.Abstractions;
using Brasileirao.Application.DTOs;
using Brasileirao.Application.Services;
using Brasileirao.Domain.Entities;
using Moq;

namespace Brasileirao.UnitTests;

public sealed class StandingsServiceTests
{
    [Fact]
    public async Task Standings_UsesAllTieBreakersAndCalculatesPosition()
    {
        // Arrange
        var teams = new[]
        {
            CreateTeam(1, "Delta", 6, 3, 2, 0, 1, 4, 2),
            CreateTeam(2, "Alfa", 6, 3, 2, 0, 1, 5, 3),
            CreateTeam(3, "Beta", 6, 3, 2, 0, 1, 5, 3),
            CreateTeam(4, "Gama", 7, 3, 2, 1, 0, 3, 1)
        };
        var repository = new Mock<ITeamRepository>();

        repository
            .Setup(instance => instance.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(teams);

        var mapper = new Mock<IMapper>();

        mapper
            .Setup(instance => instance.Map<StandingDto>(It.IsAny<Team>()))
            .Returns((Team team) => new StandingDto
            {
                TeamId = team.Id,
                Team = team.Name,
                Points = team.Points,
                Wins = team.Wins,
                GoalsFor = team.GoalsFor,
                GoalsAgainst = team.GoalsAgainst,
                GoalDifference = team.GoalsFor - team.GoalsAgainst
            });
        var service = new StandingsService(repository.Object, mapper.Object);

        // Act
        var result = await service.GetAsync(CancellationToken.None);

        // Assert
        Assert.Equal(["Gama", "Alfa", "Beta", "Delta"], result.Select(item => item.Team));
        Assert.Equal([1, 2, 3, 4], result.Select(item => item.Position));

        repository.Verify(
            instance => instance.GetAllAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        mapper.Verify(
            instance => instance.Map<StandingDto>(It.IsAny<Team>()),
            Times.Exactly(teams.Length));
    }

    private static Team CreateTeam(
        int id,
        string name,
        int points,
        int played,
        int wins,
        int draws,
        int losses,
        int goalsFor,
        int goalsAgainst) => new()
        {
            Id = id,
            Name = name,
            Points = points,
            Played = played,
            Wins = wins,
            Draws = draws,
            Losses = losses,
            GoalsFor = goalsFor,
            GoalsAgainst = goalsAgainst
        };
}
