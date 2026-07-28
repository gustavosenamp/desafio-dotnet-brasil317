using Brasileirao.Collector.Abstractions;
using Brasileirao.Collector.Models;
using Brasileirao.Domain.Common;
using Brasileirao.Domain.Entities;

namespace Brasileirao.Collector.Parsers;

public sealed class StandingRowParser : IStandingRowParser
{
    public Result<Team> Parse(StandingTableRow row)
    {
        if (!TryParse(row, out var standing))
            return Result.Failure<Team>(CollectorErrors.InvalidRow);

        if (!HasValidStatistics(standing))
            return Result.Failure<Team>(CollectorErrors.InvalidRow);

        if (standing.GoalsFor - standing.GoalsAgainst != standing.GoalDifference)
            return Result.Failure<Team>(CollectorErrors.InvalidGoalDifference);

        return Result.Success(new Team
        {
            Name = standing.Name,
            Points = standing.Points,
            Played = standing.Played,
            Wins = standing.Wins,
            Draws = standing.Draws,
            Losses = standing.Losses,
            GoalsFor = standing.GoalsFor,
            GoalsAgainst = standing.GoalsAgainst
        });
    }

    private static bool HasValidStatistics(ParsedStanding standing) =>
        standing.Played is >= 0 and <= 38 &&
        standing.Points >= 0 &&
        standing.Wins >= 0 &&
        standing.Draws >= 0 &&
        standing.Losses >= 0 &&
        standing.GoalsFor >= 0 &&
        standing.GoalsAgainst >= 0 &&
        standing.Wins + standing.Draws + standing.Losses == standing.Played &&
        standing.Wins * 3 + standing.Draws == standing.Points;

    private static bool TryParse(StandingTableRow row, out ParsedStanding standing)
    {
        standing = default;
        if (row.Cells.Count <= Columns.GoalDifference)
            return false;

        var name = ExtractTeamName(row.Cells[Columns.TeamName]);
        if (string.IsNullOrWhiteSpace(name)
            || !TryParseInteger(row.Cells[Columns.Points], out var points)
            || !TryParseInteger(row.Cells[Columns.Played], out var played)
            || !TryParseInteger(row.Cells[Columns.Wins], out var wins)
            || !TryParseInteger(row.Cells[Columns.Draws], out var draws)
            || !TryParseInteger(row.Cells[Columns.Losses], out var losses)
            || !TryParseInteger(row.Cells[Columns.GoalsFor], out var goalsFor)
            || !TryParseInteger(row.Cells[Columns.GoalsAgainst], out var goalsAgainst)
            || !TryParseInteger(row.Cells[Columns.GoalDifference], out var goalDifference))
            return false;

        standing = new(
            name,
            points,
            played,
            wins,
            draws,
            losses,
            goalsFor,
            goalsAgainst,
            goalDifference);
        return true;
    }

    private static string ExtractTeamName(string value) =>
        value.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .LastOrDefault()?
            .Trim() ?? string.Empty;

    private static bool TryParseInteger(string value, out int number)
    {
        var normalized = new string(value
            .Where(character => char.IsDigit(character) || character == '-')
            .ToArray());

        return int.TryParse(normalized, out number);
    }

    private static class Columns
    {
        public const int TeamName = 1;
        public const int Points = 2;
        public const int Played = 3;
        public const int Wins = 4;
        public const int Draws = 5;
        public const int Losses = 6;
        public const int GoalsFor = 7;
        public const int GoalsAgainst = 8;
        public const int GoalDifference = 9;
    }

    private readonly record struct ParsedStanding(
        string Name,
        int Points,
        int Played,
        int Wins,
        int Draws,
        int Losses,
        int GoalsFor,
        int GoalsAgainst,
        int GoalDifference);
}
