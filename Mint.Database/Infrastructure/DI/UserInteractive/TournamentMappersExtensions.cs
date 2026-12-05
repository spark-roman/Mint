using Mint.Common.Contracts.Mappers;
using Microsoft.Extensions.DependencyInjection;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;
using Mint.Database.Entities.UserInteractive.Tournaments.Mappers;
using TournamentEntity = Mint.Database.Entities.UserInteractive.Tournaments.TournamentEntity;

namespace Mint.Database.Infrastructure.DI.UserInteractive;

/// <summary>
/// Extension methods for tournament mappers
/// </summary>
public static class TournamentMappersExtensions
{
    /// <summary>
    /// Register tournament mappers
    /// </summary>
    /// <param name="services">Service collection</param>
    public static void RegisterTournamentMappers(this IServiceCollection services)
    {
        services.AddSingleton<IDbEntityMapper<TournamentEntity, TournamentDto>, DbTournamentMapper>();
    }
}
