using Microsoft.Extensions.DependencyInjection;
using Mint.Database.Entities.UserInteractive.Tournaments.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments.Repositories;

namespace Mint.Database.Infrastructure.DI.UserInteractive;

/// <summary>
/// Extension methods for tournament repositories
/// </summary>
public static class TournamentRepositoriesExtensions
{
    /// <summary>
    /// Register tournament repositories
    /// </summary>
    /// <param name="services">Service collection</param>
    public static void RegisterTournamentRepositories(this IServiceCollection services)
    {
        services.AddScoped<ITournamentRepository, TournamentRepository>();
    }
}
