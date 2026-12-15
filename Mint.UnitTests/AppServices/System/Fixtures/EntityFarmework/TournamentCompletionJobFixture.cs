using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mint.App.Services.Infrastructure.DI;
using Mint.App.Services.Infrastructure.DI.System.Tournaments;
using Mint.App.Services.System.Tournaments.Handlers;
using Mint.App.Services.System.Tournaments.Jobs;
using Mint.Database;
using Mint.Database.Entities.UserInteractive.Tournaments;
using Mint.Database.Entities.UserInteractive.Tournaments.Repositories;
using Mint.Database.Infrastructure.DI;
using Mint.UnitTests.AppServices.System.Fixtures.Seeding;

namespace Mint.UnitTests.AppServices.System.Fixtures.EntityFarmework;

/// <summary>
/// Fixture for <see cref="TournamentCompletionJob"/> tests with DI and EF Core.
/// Uses a single shared DbContext registered as singleton — no factory.
/// </summary>
public sealed class TournamentCompletionJobFixture : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private MintDbContext? _dbContext;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="TournamentCompletionJobFixture"/> class.
    /// </summary>
    public TournamentCompletionJobFixture()
    {
        var databaseName = "TestDatabase" + Guid.NewGuid();

        var services = new ServiceCollection();

        services.AddEntityFrameworkInMemoryDatabase();

        // Create a single shared DbContext as singleton
        var options = new DbContextOptionsBuilder<MintDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        _dbContext = new MintDbContext(options);
        services.AddSingleton(_dbContext);

        // Register factory that creates new contexts with shared options
        services.AddSingleton<IDbContextFactory<MintDbContext>>(new SharedDbContextFactory(options));

        services.RegisterDatabaseServices();

        // Remove scoped DbContext registration — we use singleton
        var dbContextDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(MintDbContext));
        if (dbContextDescriptor != null)
        {
            services.Remove(dbContextDescriptor);
        }

        services.AddSingleton(TimeProvider.System);
        services.RegisterAppServices(new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build());
        services.RegisterTournamentServices();

        _serviceProvider = services.BuildServiceProvider();

        // Seed
        TournamentCommandSeeder.Seed(_dbContext);
        _dbContext.SaveChangesAsync().GetAwaiter().GetResult();
    }

    /// <summary>
    /// Creates a service scope for resolving services.
    /// </summary>
    /// <returns>Service scope.</returns>
    public IServiceScope CreateScope()
    {
        return _serviceProvider.CreateScope();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;

        _dbContext?.Dispose();
        _serviceProvider?.Dispose();
        _disposed = true;
    }

    /// <summary>
    /// DbContextFactory that creates new contexts with shared options.
    /// </summary>
    private sealed class SharedDbContextFactory(DbContextOptions<MintDbContext> options) : IDbContextFactory<MintDbContext>
    {
        public MintDbContext CreateDbContext() => new MintDbContext(options);
    }
}
