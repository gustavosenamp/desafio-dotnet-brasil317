using Brasileirao.Collector;
using Brasileirao.Collector.Abstractions;
using Brasileirao.Collector.Configuration;
using Brasileirao.Infrastructure;
using Brasileirao.Infrastructure.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = PostgresConfiguration.CreateConnectionString(
    builder.Configuration["POSTGRES_PASSWORD"] ?? string.Empty);

builder.Services
    .AddInfrastructure(connectionString)
    .AddCollector(builder.Configuration);

using var host = builder.Build();
_ = host.Services.GetRequiredService<IOptions<CollectorOptions>>().Value;

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

using var scope = host.Services.CreateScope();

await scope.ServiceProvider
    .GetRequiredService<IStandingsCollector>()
    .RunAsync(cancellation.Token);
