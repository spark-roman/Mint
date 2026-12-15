using Microsoft.Extensions.DependencyInjection;
using Mint.App.Services.System.Tournaments.Handlers;
using Mint.App.Services.System.Tournaments.Jobs;
using Mint.Database.Entities.UserInteractive.Stats.Repositories;
using Mint.Database.Entities.UserInteractive.Tournaments.Repositories;

namespace Mint.App.Services.Infrastructure.DI.System.Tournaments;

/// <summary>
/// DI extension methods for tournament services.
/// </summary>
public static class TournamentsExtensions
{
    /// <summary>
    /// Register tournament-related services.
    /// </summary>
    /// <param name="services">Service collection.</param>
    public static void RegisterTournamentServices(this IServiceCollection services)
    {
        services.AddScoped<ITournamentRepository, TournamentRepository>();
        services.AddScoped<IUserStatsRepository, UserStatsRepository>();
        services.AddScoped<ITournamentCompletionHandler, TournamentCompletionHandler>();
        services.AddScoped<TournamentCompletionJob>();
    }
}
