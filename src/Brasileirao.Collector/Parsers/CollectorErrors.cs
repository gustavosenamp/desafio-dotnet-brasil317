using Brasileirao.Domain.Common;

namespace Brasileirao.Collector.Parsers;

public static class CollectorErrors
{
    public static readonly Error InvalidRow = new(
        "Collector.InvalidRow",
        "A linha da classificação não possui o formato esperado.");

    public static readonly Error InvalidGoalDifference = new(
        "Collector.InvalidGoalDifference",
        "O saldo de gols publicado não corresponde aos gols marcados e sofridos.");
}
