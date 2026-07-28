using Brasileirao.Application.DTOs;
using Brasileirao.Application.Services;
using Brasileirao.Application.Validators;

namespace Brasileirao.UnitTests.Validators;

public sealed class RegisterMatchValidatorTests
{
    private readonly RegisterMatchValidator _validator = new();

    [Fact]
    public async Task NegativeGoals_AreRejected()
    {
        // Arrange
        var request = new RegisterMatchDto(1, 2, -1, 0);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            failure => failure.ErrorCode == MatchErrors.NegativeGoals.Code);
    }

    [Fact]
    public async Task NonPositiveTeamId_IsRejected()
    {
        // Arrange
        var request = new RegisterMatchDto(0, 2, 1, 0);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            failure => failure.ErrorCode == MatchErrors.InvalidTeamId.Code);
    }
}
