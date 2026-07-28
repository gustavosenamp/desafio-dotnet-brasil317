using Brasileirao.Application.Abstractions;
using Brasileirao.Infrastructure.Data;
using Brasileirao.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Brasileirao.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<BrasileiraoDbContext>(
            options => options.UseNpgsql(connectionString));
        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        return services;
    }
}
