using Mint.Database;
using Mint.Database.Entities.UserInteractive.Tournaments;

namespace Mint.UnitTests.Database.Fixtures.Seeding;

/// <summary>
/// Seeder for tournament entities
/// </summary>
internal static class TournamentsSeeder
{
    /// <summary>
    /// Seed tournament settings into database context
    /// </summary>
    /// <param name="context">Database context to seed</param>
    public static void SeedSettings(MintDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.TournamentSettings.AddRange(
            new TournamentSettingEntity
            {
                Id = 1,
                Name = "WinningPoints",
                Description = "Points threshold to complete the tournament",
                Type = TournamentSettingType.Number
            },
            new TournamentSettingEntity
            {
                Id = 2,
                Name = "WinnerPlaces",
                Description = "Number of winner places to calculate",
                Type = TournamentSettingType.Number
            },
            new TournamentSettingEntity
            {
                Id = 3,
                Name = "EndDate",
                Description = "Tournament end date (used when completion condition is Date)",
                Type = TournamentSettingType.Date
            });
    }
}
