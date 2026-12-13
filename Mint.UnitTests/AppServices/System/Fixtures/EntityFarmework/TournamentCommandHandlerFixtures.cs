using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mint.App.Services.Infrastructure.DI;
using Mint.App.Services.Infrastructure.DI.UserInteractive.Profiles;
using Mint.App.Services.System.Bot.Handlers.Commands;
using Mint.App.Services.System.Bot.Handlers.Messages;
using Mint.App.Services.UserInteractive.Profiles.Handlers;
using Mint.Database;
using Mint.Database.Entities.Users;
using Mint.Database.Infrastructure.DI;
using Mint.UnitTests.AppServices.System.Fixtures.Seeding;
using Telegram.Bot.Types;

namespace Mint.UnitTests.AppServices.System.Fixtures.EntityFarmework;

/// <summary>
/// Fixture for <see cref="TournamentCommandHandler"/> tests with EF Core and DI.
/// </summary>
public sealed class TournamentCommandHandlerFixture : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="TournamentCommandHandlerFixture"/> class.
    /// </summary>
    public TournamentCommandHandlerFixture()
    {
        var databaseName = "TestDatabase" + Guid.NewGuid();

        var services = new ServiceCollection();

        services.RegisterDatabaseServices();
        services.AddEntityFrameworkInMemoryDatabase();
        services.AddDbContextFactory<MintDbContext>(options => options.UseInMemoryDatabase(databaseName));

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IMessageFormatter, MessageFormatter>();
        services.RegisterAppServices(new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build());
        services.RegisterUserProfileHandlers();
        services.AddScoped<TournamentCommandHandler>();

        _serviceProvider = services.BuildServiceProvider();

        SeedDatabase();
    }

    /// <summary>
    /// Seeds the database with test data.
    /// </summary>
    private void SeedDatabase()
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();

        using var context = dbContextFactory.CreateDbContextAsync().GetAwaiter().GetResult();
        TournamentCommandSeeder.Seed(context);
        context.SaveChangesAsync().GetAwaiter().GetResult();
    }

    /// <summary>
    /// Creates a service scope for resolving services.
    /// </summary>
    /// <returns>Service scope.</returns>
    public IServiceScope CreateScope()
    {
        return _serviceProvider.CreateScope();
    }

    /// <summary>
    /// Creates a Telegram user from an in-memory database entity using the service scope.
    /// </summary>
    /// <param name="scope">Service scope to resolve DbContext.</param>
    /// <param name="externalUserId">External user ID to look up.</param>
    /// <returns>Telegram Bot User.</returns>
    public static User CreateTelegramUserFromDb(IServiceScope scope, long externalUserId)
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>().CreateDbContext();
        var entity = dbContext.Users.First(u => u.ExternalUserId == externalUserId);
        return new User
        {
            Id = (int)entity.ExternalUserId,
            IsBot = false,
            FirstName = entity.FirstName ?? string.Empty,
            LastName = entity.LastName ?? string.Empty,
            Username = entity.UserName
        };
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;

        _serviceProvider?.Dispose();
        _disposed = true;
    }
}
