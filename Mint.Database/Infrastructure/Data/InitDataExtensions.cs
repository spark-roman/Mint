using Microsoft.EntityFrameworkCore;
using Mint.Database.Infrastructure.Data.Bonuses;
using Mint.Database.Infrastructure.Data.Bot;
using Mint.Database.Infrastructure.Data.Promts;
using Mint.Database.Infrastructure.Data.Ranks;
using Mint.Database.Infrastructure.Data.Settings;
using Mint.Database.Infrastructure.Data.Tournaments;

namespace Mint.Database.Infrastructure.Data;

/// <summary>
/// Extension methods for initializing data.
/// </summary>
public static class InitDataExtensions
{
    /// <summary>
    /// Initializes data in the database.
    /// </summary>
    /// <param name="modelBuilder">Model builder.</param>
    public static void InitData(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.InitBonusData();
        modelBuilder.InitPromtsData();
        modelBuilder.InitRankConfigData();
        modelBuilder.InitBotData();
        modelBuilder.InitSettingsData();
        modelBuilder.InitTournamentData();
    }
}
