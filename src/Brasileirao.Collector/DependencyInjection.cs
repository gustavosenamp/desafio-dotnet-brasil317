using Brasileirao.Collector.Abstractions;
using Brasileirao.Collector.Configuration;
using Brasileirao.Collector.Parsers;
using Brasileirao.Collector.Selenium;
using Brasileirao.Collector.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Brasileirao.Collector;

public static class DependencyInjection
{
    public static IServiceCollection AddCollector(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<CollectorOptions>()
            .Bind(configuration.GetSection(CollectorOptions.SectionName))
            .PostConfigure(options =>
                options.SeleniumRemoteUrl = configuration["SELENIUM_REMOTE_URL"])
            .Validate(options => Uri.TryCreate(
                    options.StandingsUrl,
                    UriKind.Absolute,
                    out _),
                "Collector:StandingsUrl deve ser uma URL absoluta.")
            .Validate(options => options.ExpectedTeamCount > 0,
                "Collector:ExpectedTeamCount deve ser maior que zero.")
            .Validate(options => options.WaitTimeoutSeconds > 0,
                "Collector:WaitTimeoutSeconds deve ser maior que zero.")
            .ValidateOnStart();

        services.AddSingleton<IWebDriverFactory, SeleniumWebDriverFactory>();
        services.AddSingleton<IStandingsPageReader, SeleniumStandingsPageReader>();
        services.AddSingleton<IStandingRowParser, StandingRowParser>();
        services.AddScoped<IStandingsCollector, StandingsCollector>();

        return services;
    }
}
