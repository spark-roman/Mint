using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mint.Database;
using Mint.Database.Infrastructure.DI;
using Mint.Database.Infrastructure.DI.UserInteractive;
using Mint.Database.Seeding;
using Mint.UnitTests.Database.Fixtures.Seeding;

namespace Mint.UnitTests.Database.Fixtures.EntityFramework;

/// <summary>
/// Repository test fixture for tournament tests.
/// Seeds tournament settings and sample tournament data.
/// </summary>
public class TournamentRepositoryFixture
{
    /// <summary>
    /// Service provider
    /// </summary>
    public ServiceProvider ServiceProvider { get; init; }

    /// <summary>
    /// Database name for in-memory database
    /// </summary>
    public string DatabaseName { get; }

    /// <summary>
    /// Initial constructor
    /// </summary>
    public TournamentRepositoryFixture()
    {
        DatabaseName = "TournamentTestDatabase" + Guid.NewGuid();

        var services = new ServiceCollection();

        services.RegisterDatabaseServices();
        services.RegisterTournamentMappers();
        services.RegisterTournamentRepositories();
        services.AddEntityFrameworkInMemoryDatabase();
        services.AddDbContextFactory<MintDbContext>(options => options.UseInMemoryDatabase(DatabaseName));

        ServiceProvider = services.BuildServiceProvider();

        SeedDatabase();
    }

    /// <summary>
    /// Seed database with tournament settings and sample data.
    /// </summary>
    private void SeedDatabase()
    {
        using var scope = ServiceProvider.CreateScope();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();

        using var context = dbContextFactory.CreateDbContextAsync().GetAwaiter().GetResult();
        UsersSeeder.Seed(context);
        TournamentsSeeder.SeedSettings(context);
        context.SaveChangesAsync().GetAwaiter().GetResult();
    }

    /// <summary>
    /// Resets the database by creating a new instance.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    public async Task ResetAsync(CancellationToken cancellationToken = default)
    {
        // InMemory database cannot be reset, so we just clear the tracked entities
        using var scope = ServiceProvider.CreateScope();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        context.TournamentSettingNumberValues.RemoveRange(context.TournamentSettingNumberValues);
        context.TournamentSettingDateValues.RemoveRange(context.TournamentSettingDateValues);
        context.TournamentSettings.RemoveRange(context.TournamentSettings);
        context.Tournaments.RemoveRange(context.Tournaments);

        await context.SaveChangesAsync(cancellationToken);
    }
}
