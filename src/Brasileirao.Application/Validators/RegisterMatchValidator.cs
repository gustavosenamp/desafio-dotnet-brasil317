using Brasileirao.Application.DTOs;
using Brasileirao.Application.Services;
using FluentValidation;

namespace Brasileirao.Application.Validators;

public sealed class RegisterMatchValidator : AbstractValidator<RegisterMatchDto>
{
    public RegisterMatchValidator()
    {
        RuleFor(match => match.HomeTeamId)
            .GreaterThan(0)
            .WithErrorCode(MatchErrors.InvalidTeamId.Code)
            .WithMessage(MatchErrors.InvalidTeamId.Description);

        RuleFor(match => match.AwayTeamId)
            .GreaterThan(0)
            .WithErrorCode(MatchErrors.InvalidTeamId.Code)
            .WithMessage(MatchErrors.InvalidTeamId.Description);

        RuleFor(match => match.HomeTeamGoals)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode(MatchErrors.NegativeGoals.Code)
            .WithMessage(MatchErrors.NegativeGoals.Description);

        RuleFor(match => match.AwayTeamGoals)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode(MatchErrors.NegativeGoals.Code)
            .WithMessage(MatchErrors.NegativeGoals.Description);
    }
}
