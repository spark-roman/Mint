using Mint.Database;
using Mint.Database.Entities.Bot.Commands;
using Mint.Database.Entities.Bot.Commands.Initializers;
using Mint.Database.Entities.UserInteractive.Tournaments;
using Mint.Database.Entities.Users;
using Mint.Database.Entities.UserInteractive.Stats;

namespace Mint.UnitTests.AppServices.System.Fixtures.Seeding;

/// <summary>
/// Seeder for tournament command test data using EF Core entities.
/// </summary>
internal static class TournamentCommandSeeder
{
    /// <summary>
    /// Seeds the database with scenarios, steps, buttons, tournaments, settings, users and stats.
    /// </summary>
    /// <param name="context">Database context to seed.</param>
    public static void Seed(MintDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var botInitializer = new BotInitializer();

        var stepTypes = botInitializer.GetStepTypes();
        var scenarios = botInitializer.GetScenarios();
        var steps = botInitializer.GetSteps();
        var buttons = botInitializer.GetButtons();

        foreach (var stepType in stepTypes)
            context.StepTypes.Add(stepType);

        foreach (var scenario in scenarios)
            context.Scenarios.Add(scenario);

        foreach (var step in steps)
            context.Steps.Add(step);

        foreach (var button in buttons)
            context.Buttons.Add(button);

        // Seed tournament settings templates
        context.TournamentSettings.AddRange(
            new TournamentSettingEntity
            {
                Id = 1,
                Name = "WinningPoints",
                Description = "Points needed to win",
                Type = TournamentSettingType.Number
            },
            new TournamentSettingEntity
            {
                Id = 2,
                Name = "WinnerPlaces",
                Description = "Number of winner places",
                Type = TournamentSettingType.Number
            },
            new TournamentSettingEntity
            {
                Id = 3,
                Name = "EndDate",
                Description = "Tournament end date",
                Type = TournamentSettingType.Date
            });

        // Seed active tournament
        var futureDate = DateTimeOffset.UtcNow.AddDays(7);
        context.Tournaments.Add(
            new TournamentEntity
            {
                Id = 1,
                Name = "Декабрьский марафон",
                Description = "Соревнования за звание лучшего прогнозиста месяца!",
                Status = TournamentStatus.Active,
                StartedAt = DateTimeOffset.UtcNow.AddDays(-7),
                EndedAt = null
            });

        // Seed number values for the tournament
        context.TournamentSettingNumberValues.AddRange(
            new TournamentSettingNumberValueEntity
            {
                Id = 1,
                TournamentId = 1,
                SettingId = 1,
                NumberValue = 500m
            },
            new TournamentSettingNumberValueEntity
            {
                Id = 2,
                TournamentId = 1,
                SettingId = 2,
                NumberValue = 10m
            });

        // Seed date values for the tournament
        context.TournamentSettingDateValues.Add(
            new TournamentSettingDateValueEntity
            {
                Id = 1,
                TournamentId = 1,
                SettingId = 3,
                DateValue = futureDate
            });

        // Seed users with stats for top users testing
        context.Users.AddRange(
            new UserEntity
            {
                Id = 1,
                ExternalUserId = 1001,
                SystemType = 1,
                FirstName = "Alice",
                LastName = "Smith",
                UserName = "alice.smith",
                CreatedAt = DateTimeOffset.UtcNow,
                Status = 1
            },
            new UserEntity
            {
                Id = 2,
                ExternalUserId = 1002,
                SystemType = 1,
                FirstName = "Bob",
                LastName = "Johnson",
                UserName = "bob.johnson",
                CreatedAt = DateTimeOffset.UtcNow,
                Status = 1
            },
            new UserEntity
            {
                Id = 3,
                ExternalUserId = 1003,
                SystemType = 1,
                FirstName = "Charlie",
                LastName = "Brown",
                UserName = "charlie.brown",
                CreatedAt = DateTimeOffset.UtcNow,
                Status = 1
            });

        context.UserStats.AddRange(
            new UserStatsEntity
            {
                Id = 1,
                UserId = 1,
                RankPoints = 250,
                TotalWins = 10,
                TotalLosses = 5,
                ReferralCount = 2
            },
            new UserStatsEntity
            {
                Id = 2,
                UserId = 2,
                RankPoints = 500,
                TotalWins = 20,
                TotalLosses = 8,
                ReferralCount = 5
            },
            new UserStatsEntity
            {
                Id = 3,
                UserId = 3,
                RankPoints = 100,
                TotalWins = 3,
                TotalLosses = 7,
                ReferralCount = 0
            });

        context.SaveChanges();
    }
}
