using Brasileirao.Application.Abstractions;
using Brasileirao.Application.DTOs;
using Brasileirao.Application.Services;
using Brasileirao.Domain.Entities;
using FluentValidation;
using FluentValidation.Results;
using Moq;

namespace Brasileirao.UnitTests;

public sealed class MatchServiceTests
{
    [Fact]
    public async Task SameTeam_IsRejectedBeforeRepositoryAccess()
    {
        // Arrange
        var repository = new Mock<ITeamRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var validator = CreateValidValidator();
        var service = new MatchService(repository.Object, unitOfWork.Object, validator.Object);
        var request = new RegisterMatchDto(1, 1, 2, 1);

        // Act
        var result = await service.RegisterAsync(request, CancellationToken.None);

        // Assert
        Assert.Equal(MatchErrors.SameTeam, result.Error);
        repository.Verify(
            instance => instance.GetByIdsForUpdateAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
        unitOfWork.Verify(
            instance => instance.ExecuteAsync(
                It.IsAny<Func<CancellationToken, Task>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Victory_UpdatesBothTeamsAndAwardsThreePoints()
    {
        // Arrange
        var home = CreateTeam(1, "Casa");
        var away = CreateTeam(2, "Fora");
        var repository = CreateRepository(home, away);
        var unitOfWork = CreateUnitOfWork();
        var validator = CreateValidValidator();
        var service = new MatchService(repository.Object, unitOfWork.Object, validator.Object);
        var request = new RegisterMatchDto(1, 2, 3, 1);

        // Act
        var result = await service.RegisterAsync(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal((3, 1, 1, 0, 0, 3, 1),
            (home.Points, home.Played, home.Wins, home.Draws, home.Losses, home.GoalsFor, home.GoalsAgainst));
        Assert.Equal((0, 1, 0, 0, 1, 1, 3),
            (away.Points, away.Played, away.Wins, away.Draws, away.Losses, away.GoalsFor, away.GoalsAgainst));
        repository.Verify(
            instance => instance.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
        unitOfWork.Verify(
            instance => instance.ExecuteAsync(
                It.IsAny<Func<CancellationToken, Task>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
        repository.Verify(
            instance => instance.GetByIdsForUpdateAsync(
                home.Id,
                away.Id,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Draw_AwardsOnePointToEachTeam()
    {
        // Arrange
        var home = CreateTeam(1, "Casa");
        var away = CreateTeam(2, "Fora");
        var repository = CreateRepository(home, away);
        var unitOfWork = CreateUnitOfWork();
        var validator = CreateValidValidator();
        var service = new MatchService(repository.Object, unitOfWork.Object, validator.Object);
        var request = new RegisterMatchDto(1, 2, 2, 2);

        // Act
        var result = await service.RegisterAsync(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal((1, 1), (home.Points, home.Draws));
        Assert.Equal((1, 1), (away.Points, away.Draws));
        repository.Verify(
            instance => instance.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task TeamAtMatchLimit_IsRejectedWithoutChangingStatistics()
    {
        // Arrange
        var home = CreateTeam(1, "Casa");
        home.Played = 38;
        home.Wins = 38;
        home.Points = 114;
        var away = CreateTeam(2, "Fora");
        var repository = CreateRepository(home, away);
        var unitOfWork = CreateUnitOfWork();
        var validator = CreateValidValidator();
        var service = new MatchService(repository.Object, unitOfWork.Object, validator.Object);
        var request = new RegisterMatchDto(1, 2, 1, 0);

        // Act
        var result = await service.RegisterAsync(request, CancellationToken.None);

        // Assert
        Assert.Equal(MatchErrors.MatchLimitReached, result.Error);
        Assert.Equal((38, 114), (home.Played, home.Points));
        Assert.Equal(0, away.Played);
        repository.Verify(
            instance => instance.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
        unitOfWork.Verify(
            instance => instance.ExecuteAsync(
                It.IsAny<Func<CancellationToken, Task>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private static Mock<ITeamRepository> CreateRepository(Team home, Team away)
    {
        var repository = new Mock<ITeamRepository>();
        repository
            .Setup(instance => instance.GetByIdsForUpdateAsync(
                home.Id,
                away.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([home, away]);
        repository
            .Setup(instance => instance.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        return repository;
    }

    private static Mock<IUnitOfWork> CreateUnitOfWork()
    {
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork
            .Setup(instance => instance.ExecuteAsync(
                It.IsAny<Func<CancellationToken, Task>>(),
                It.IsAny<CancellationToken>()))
            .Returns((Func<CancellationToken, Task> operation, CancellationToken cancellationToken) =>
                operation(cancellationToken));
        return unitOfWork;
    }

    private static Mock<IValidator<RegisterMatchDto>> CreateValidValidator()
    {
        var validator = new Mock<IValidator<RegisterMatchDto>>();
        validator
            .Setup(instance => instance.ValidateAsync(
                It.IsAny<RegisterMatchDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        return validator;
    }

    private static Team CreateTeam(int id, string name) => new()
    {
        Id = id,
        Name = name
    };
}
