using Brasileirao.Collector.Models;
using Brasileirao.Collector.Parsers;

namespace Brasileirao.UnitTests.Collector;

public sealed class StandingRowParserTests
{
    private readonly StandingRowParser _parser = new();

    [Fact]
    public void ValidRow_ReturnsTeamWithPublishedStatistics()
    {
        // Arrange
        var row = CreateRow("1º", "PAL\nPalmeiras", "44", "20", "13", "5", "2", "34", "16", "18");

        // Act
        var result = _parser.Parse(row);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Palmeiras", result.Value!.Name);
        Assert.Equal(44, result.Value.Points);
        Assert.Equal(18, result.Value.GoalsFor - result.Value.GoalsAgainst);
    }

    [Fact]
    public void InvalidNumber_ReturnsInvalidRowError()
    {
        // Arrange
        var row = CreateRow("1º", "Palmeiras", "não informado", "20", "13", "5", "2", "34", "16", "18");

        // Act
        var result = _parser.Parse(row);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(CollectorErrors.InvalidRow, result.Error);
    }

    [Fact]
    public void InconsistentGoalDifference_ReturnsSpecificError()
    {
        // Arrange
        var row = CreateRow("1º", "Palmeiras", "44", "20", "13", "5", "2", "34", "16", "99");

        // Act
        var result = _parser.Parse(row);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(CollectorErrors.InvalidGoalDifference, result.Error);
    }

    private static StandingTableRow CreateRow(params string[] cells) => new(cells);
}
