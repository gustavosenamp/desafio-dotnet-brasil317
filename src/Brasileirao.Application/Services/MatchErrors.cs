using Brasileirao.Domain.Common;

namespace Brasileirao.Application.Services;

public static class MatchErrors
{
    public static readonly Error SameTeam = new("Match.SameTeam", "Um time não pode jogar contra ele mesmo.");
    public static readonly Error TeamNotFound = new("Match.TeamNotFound", "Um ou ambos os times não foram encontrados.");
    public static readonly Error InvalidTeamId = new("Match.InvalidTeamId", "O identificador do time deve ser maior que zero.");
    public static readonly Error NegativeGoals = new("Match.NegativeGoals", "A quantidade de gols não pode ser negativa.");
    public static readonly Error MatchLimitReached = new("Team.MatchLimitReached", "O time já disputou 38 partidas.");
}
