using Brasileirao.Application.Services;
using Brasileirao.Domain.Common;

namespace Brasileirao.Api;

internal static class ErrorExtensions
{
    public static IResult ToHttpResult(this Error error) => error switch
    {
        _ when error == MatchErrors.TeamNotFound => Results.NotFound(new { error.Code, error.Description }),
        _ when error == MatchErrors.SameTeam ||
               error == MatchErrors.InvalidTeamId ||
               error == MatchErrors.NegativeGoals ||
               error == MatchErrors.MatchLimitReached =>
            Results.BadRequest(new { error.Code, error.Description }),
        _ => Results.Problem(error.Description, statusCode: 422, title: error.Code)
    };
}
