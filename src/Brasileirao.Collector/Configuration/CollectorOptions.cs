namespace Brasileirao.Collector.Configuration;

public sealed class CollectorOptions
{
    public const string SectionName = "Collector";
    public const string DefaultUrl =
        "https://www.futebolinterior.com.br/campeonato/brasileirao-serie-a-2026/";

    public string StandingsUrl { get; set; } = DefaultUrl;
    public string? SeleniumRemoteUrl { get; set; }
    public int ExpectedTeamCount { get; set; } = 20;
    public int WaitTimeoutSeconds { get; set; } = 30;
}
