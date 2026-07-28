using Brasileirao.Application.Abstractions;
using Brasileirao.Collector.Abstractions;
using Microsoft.Extensions.Logging;

namespace Brasileirao.Collector.Services;

public sealed class StandingsCollector(
    IStandingsPageReader pageReader,
    IStandingRowParser rowParser,
    ITeamRepository teamRepository,
    ILogger<StandingsCollector> logger) : IStandingsCollector
{
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Iniciando coleta da classificação.");
        var rows = pageReader.Read(cancellationToken);
        var processed = 0;
        var skipped = 0;

        foreach (var row in rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var teamResult = rowParser.Parse(row);

            if (teamResult.IsFailure)
            {
                logger.LogWarning(
                    "Linha ignorada: {ErrorCode} - {Description}",
                    teamResult.Error.Code,
                    teamResult.Error.Description);
                skipped++;
                continue;
            }

            await teamRepository.UpsertAsync(teamResult.Value!, cancellationToken);
            processed++;
        }

        await teamRepository.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Coleta concluída. {ProcessedCount} linhas válidas e {SkippedCount} linhas ignoradas.",
            processed,
            skipped);
    }
}
