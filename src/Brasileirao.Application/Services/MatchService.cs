using Brasileirao.Application.Abstractions;
using Brasileirao.Application.DTOs;
using Brasileirao.Domain.Common;
using Brasileirao.Domain.Entities;
using FluentValidation;

namespace Brasileirao.Application.Services;

public sealed class MatchService(
    ITeamRepository teams,
    IUnitOfWork unitOfWork,
    IValidator<RegisterMatchDto> validator) : IMatchService
{
    public async Task<Result> RegisterAsync(
        RegisterMatchDto request,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var failure = validation.Errors[0];
            return Result.Failure(new Error(failure.ErrorCode, failure.ErrorMessage));
        }

        if (request.HomeTeamId == request.AwayTeamId)
            return Result.Failure(MatchErrors.SameTeam);

        var result = Result.Success();

        await unitOfWork.ExecuteAsync(async transactionCancellationToken =>
        {
            var lockedTeams = await teams.GetByIdsForUpdateAsync(
                request.HomeTeamId,
                request.AwayTeamId,
                transactionCancellationToken);

            var home = lockedTeams.SingleOrDefault(team => team.Id == request.HomeTeamId);
            var away = lockedTeams.SingleOrDefault(team => team.Id == request.AwayTeamId);

            if (home is null || away is null)
            {
                result = Result.Failure(MatchErrors.TeamNotFound);
                return;
            }

            if (home.Played >= 38 || away.Played >= 38)
            {
                result = Result.Failure(MatchErrors.MatchLimitReached);
                return;
            }

            ApplyMatchResult(home, request.HomeTeamGoals, request.AwayTeamGoals);
            ApplyMatchResult(away, request.AwayTeamGoals, request.HomeTeamGoals);
            await teams.SaveChangesAsync(transactionCancellationToken);
        }, cancellationToken);

        return result;
    }

    private static void ApplyMatchResult(Team team, int goalsFor, int goalsAgainst)
    {
        team.Played++;
        team.GoalsFor += goalsFor;
        team.GoalsAgainst += goalsAgainst;

        if (goalsFor > goalsAgainst)
        {
            team.Wins++;
            team.Points += 3;
            return;
        }

        if (goalsFor == goalsAgainst)
        {
            team.Draws++;
            team.Points++;
            return;
        }

        team.Losses++;
    }
}
