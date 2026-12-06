using Microsoft.Extensions.DependencyInjection;
using Mint.Common.Contracts.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;
using Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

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
        services.AddSingleton<IDbTournamentWithSettingsMapper, DbTournamentWithSettingsMapper>();
        services.AddSingleton<IDbEntityMapper<TournamentSettingNumberValueEntity, TournamentSettingNumberValueDto>, DbTournamentSettingNumberValueMapper>();
        services.AddSingleton<IDbEntityMapper<TournamentSettingDateValueEntity, TournamentSettingDateValueDto>, DbTournamentSettingDateValueMapper>();
    }
}
