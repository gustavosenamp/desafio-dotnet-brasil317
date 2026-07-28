using Brasileirao.Api;
using Brasileirao.Application.Abstractions;
using Brasileirao.Application.DTOs;
using Brasileirao.Application.Mappings;
using Brasileirao.Application.Services;
using Brasileirao.Application.Validators;
using Brasileirao.Infrastructure;
using Brasileirao.Infrastructure.Configuration;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);
var connectionString = PostgresConfiguration.CreateConnectionString(
    builder.Configuration["POSTGRES_PASSWORD"] ?? string.Empty);

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddAutoMapper(configuration => { }, typeof(TeamProfile).Assembly);
builder.Services.AddScoped<IMatchService, MatchService>();
builder.Services.AddScoped<IStandingsService, StandingsService>();
builder.Services.AddScoped<IValidator<RegisterMatchDto>, RegisterMatchValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Brasileirão API v1");
    options.RoutePrefix = "swagger";
});

var api = app.MapGroup("/api")
    .WithTags("Brasileirão");

api.MapPost("/matches", async (RegisterMatchDto request, IMatchService service, CancellationToken ct) =>
{
    var result = await service.RegisterAsync(request, ct);
    return result.IsSuccess
        ? Results.Created("/api/standings", new { message = "Resultado registrado com sucesso." })
        : result.Error.ToHttpResult();
})
.WithName("RegisterMatch")
.WithSummary("Registra o resultado de uma partida")
.WithDescription("Atualiza automaticamente as estatísticas dos dois times.")
.Produces(StatusCodes.Status201Created)
.ProducesProblem(StatusCodes.Status400BadRequest)
.ProducesProblem(StatusCodes.Status404NotFound);

api.MapGet("/standings", async (IStandingsService service, CancellationToken ct) =>
    Results.Ok(await service.GetAsync(ct)))
    .WithName("GetStandings")
    .WithSummary("Consulta a classificação completa")
    .Produces<IReadOnlyList<StandingDto>>(StatusCodes.Status200OK);

api.MapGet("/standings/libertadores", async (IStandingsService service, CancellationToken ct) =>
    Results.Ok((await service.GetAsync(ct)).Where(x => x.Position is >= 1 and <= 6)))
    .WithName("GetLibertadoresStandings")
    .WithSummary("Consulta os classificados para a Libertadores")
    .Produces<IEnumerable<StandingDto>>(StatusCodes.Status200OK);

api.MapGet("/standings/sudamericana", async (IStandingsService service, CancellationToken ct) =>
    Results.Ok((await service.GetAsync(ct)).Where(x => x.Position is >= 7 and <= 11)))
    .WithName("GetSudamericanaStandings")
    .WithSummary("Consulta os classificados para a Sul-Americana")
    .Produces<IEnumerable<StandingDto>>(StatusCodes.Status200OK);

api.MapGet("/standings/relegation", async (IStandingsService service, CancellationToken ct) =>
    Results.Ok((await service.GetAsync(ct)).Where(x => x.Position is >= 17 and <= 20)))
    .WithName("GetRelegationStandings")
    .WithSummary("Consulta os times na zona de rebaixamento")
    .Produces<IEnumerable<StandingDto>>(StatusCodes.Status200OK);

app.Run();

public partial class Program;
