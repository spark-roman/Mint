using Microsoft.Extensions.DependencyInjection;
using Mint.Database.Infrastructure.DI.Accounts;
using Mint.Database.Infrastructure.DI.Transactions;
using Mint.Database.Infrastructure.DI.UserInteractive;
using Mint.Database.Infrastructure.DI.Users;
using Mint.Database.Infrastructure.DI.System;
using Mint.Database.Infrastructure.DI.Bot;
using Mint.Database.Infrastructure.DI.News;

namespace Mint.Database.Infrastructure.DI;

/// <summary>
/// Database extensions
/// </summary>
public static class DatabaseExtensions
{
    /// <summary>
    /// Register entity mappers
    /// </summary>
    /// <param name="services">Service collection</param>
    public static void RegisterDatabaseServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        
        services.RegisterUserMappers();
        services.RegisterUserRepositories();
        services.RegisterAccountMappers();
        services.RegisterAccountRepositories();
        services.RegisterTransactionMappers();
        services.RegisterTransactionRepositories();
        services.RegisterDuelMappers();
        services.RegisterDuelRepositories();
        services.RegisterUserStatsMappers();
        services.RegisterUserStatsRepositories();
        services.RegisterUserBonusStatsMappers();
        services.RegisterUserBonusStatsRepositories();
        services.RegisterVoteMappers();
        services.RegisterVoteRepositories();
        services.RegisterAiPromptMappers();
        services.RegisterAiPromptRepositories();
        services.RegisterBotMappers();
        services.RegisterBotRepositories();
        services.RegisterCategoryMappers();
        services.RegisterCategoryRepositories();
        services.RegisterNewsMappers();
        services.RegisterNewsRepositories();
        services.RegisterSettingMappers();
        services.RegisterSettingRepositories();
        services.RegisterPayoutMappers();
        services.RegisterPayoutRepositories();
        services.RegisterTournamentMappers();
        services.RegisterTournamentRepositories();
    }
}
