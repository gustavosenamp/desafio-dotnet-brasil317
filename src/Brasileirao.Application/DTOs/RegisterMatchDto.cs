namespace Brasileirao.Application.DTOs;

public sealed record RegisterMatchDto(
    int HomeTeamId,
    int AwayTeamId,
    int HomeTeamGoals,
    int AwayTeamGoals);
