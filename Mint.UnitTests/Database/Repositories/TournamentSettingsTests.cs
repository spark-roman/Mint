using Mint.Database;
using Mint.Database.Entities.UserInteractive.Tournaments;
using Mint.Database.Entities.UserInteractive.Tournaments.Repositories;
using Mint.UnitTests.Database.Fixtures.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Mint.UnitTests.Database.Repositories;

/// <summary>
/// Tests for tournament settings values in <see cref="TournamentRepository"/>
/// </summary>
public class TournamentSettingsTests : IClassFixture<TournamentRepositoryFixture>
{
    private readonly TournamentRepositoryFixture _fixture;

    /// <summary>
    /// Initial constructor
    /// </summary>
    /// <param name="fixture">Repository fixture</param>
    public TournamentSettingsTests(TournamentRepositoryFixture fixture)
    {
        ArgumentNullException.ThrowIfNull(fixture);
        _fixture = fixture;
    }

    /// <summary>
    /// Verifies that getting a tournament with number settings includes them.
    /// </summary>
    [Fact]
    public async Task GetTournamentByIdAsync_WithNumberSettings_ReturnsNumberValues()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Турнир с настройками", TournamentStatus.Active, CancellationToken.None);

        await using var context = await dbContextFactory.CreateDbContextAsync(CancellationToken.None);
        context.TournamentSettingNumberValues.AddRange(
            new TournamentSettingNumberValueEntity
            {
                TournamentId = tournamentId,
                SettingId = 1,
                NumberValue = 1000m
            },
            new TournamentSettingNumberValueEntity
            {
                TournamentId = tournamentId,
                SettingId = 2,
                NumberValue = 10m
            });
        await context.SaveChangesAsync(CancellationToken.None);

        // Act
        var result = await repository.GetTournamentByIdAsync(tournamentId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.NumberValues.Count);
        Assert.Contains(result.NumberValues, nv => nv.SettingId == 1 && nv.NumberValue == 1000m);
        Assert.Contains(result.NumberValues, nv => nv.SettingId == 2 && nv.NumberValue == 10m);
    }

    /// <summary>
    /// Verifies that getting a tournament with date settings includes them.
    /// </summary>
    [Fact]
    public async Task GetTournamentByIdAsync_WithDateSettings_ReturnsDateValues()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Турнир с датой", TournamentStatus.Active, CancellationToken.None);

        var endDate = DateTimeOffset.UtcNow.AddDays(30);
        await using var context = await dbContextFactory.CreateDbContextAsync(CancellationToken.None);
        context.TournamentSettingDateValues.Add(new TournamentSettingDateValueEntity
        {
            TournamentId = tournamentId,
            SettingId = 3,
            DateValue = endDate
        });
        await context.SaveChangesAsync(CancellationToken.None);

        // Act
        var result = await repository.GetTournamentByIdAsync(tournamentId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.DateValues);
        Assert.Equal(3, result.DateValues.First().SettingId);
        Assert.Equal(endDate.Date, result.DateValues.First().DateValue.Date);
    }

    /// <summary>
    /// Verifies that getting a tournament with both number and date settings includes both.
    /// </summary>
    [Fact]
    public async Task GetTournamentByIdAsync_WithAllSettings_ReturnsAllValues()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Полный турнир", TournamentStatus.Active, CancellationToken.None);

        var endDate = DateTimeOffset.UtcNow.AddDays(30);
        await using var context = await dbContextFactory.CreateDbContextAsync(CancellationToken.None);
        context.TournamentSettingNumberValues.AddRange(
            new TournamentSettingNumberValueEntity
            {
                TournamentId = tournamentId,
                SettingId = 1,
                NumberValue = 1000m
            },
            new TournamentSettingNumberValueEntity
            {
                TournamentId = tournamentId,
                SettingId = 2,
                NumberValue = 10m
            });
        context.TournamentSettingDateValues.Add(new TournamentSettingDateValueEntity
        {
            TournamentId = tournamentId,
            SettingId = 3,
            DateValue = endDate
        });
        await context.SaveChangesAsync(CancellationToken.None);

        // Act
        var result = await repository.GetTournamentByIdAsync(tournamentId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.NumberValues.Count);
        Assert.Single(result.DateValues);
        Assert.Contains(result.NumberValues, nv => nv.SettingId == 1 && nv.NumberValue == 1000m);
        Assert.Contains(result.NumberValues, nv => nv.SettingId == 2 && nv.NumberValue == 10m);
        Assert.Contains(result.DateValues, dv => dv.SettingId == 3);
    }

    /// <summary>
    /// Verifies that getting a tournament without settings returns empty collections.
    /// </summary>
    [Fact]
    public async Task GetTournamentByIdAsync_WithoutSettings_ReturnsEmptyCollections()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Турнир без настроек", TournamentStatus.Active, CancellationToken.None);

        // Act
        var result = await repository.GetTournamentByIdAsync(tournamentId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.NumberValues);
        Assert.Empty(result.DateValues);
    }

    /// <summary>
    /// Verifies that getting an active tournament includes settings.
    /// </summary>
    [Fact]
    public async Task GetActiveTournamentAsync_WithSettings_ReturnsSettings()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Активный с настройками", TournamentStatus.Active, CancellationToken.None);

        await using var context = await dbContextFactory.CreateDbContextAsync(CancellationToken.None);
        context.TournamentSettingNumberValues.Add(new TournamentSettingNumberValueEntity
        {
            TournamentId = tournamentId,
            SettingId = 1,
            NumberValue = 500m
        });
        await context.SaveChangesAsync(CancellationToken.None);

        // Act
        var result = await repository.GetActiveTournamentAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.NumberValues);
        Assert.Equal(1, result.NumberValues.First().SettingId);
        Assert.Equal(500m, result.NumberValues.First().NumberValue);
    }

    /// <summary>
    /// Verifies that settings from different tournaments are not mixed.
    /// </summary>
    [Fact]
    public async Task GetTournamentByIdAsync_DifferentTournaments_DontMixSettings()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var tournament1Id = await CreateTournamentInContext(dbContextFactory, "Турнир 1", TournamentStatus.Active, CancellationToken.None);
        var tournament2Id = await CreateTournamentInContext(dbContextFactory, "Турнир 2", TournamentStatus.Active, CancellationToken.None);

        await using var context = await dbContextFactory.CreateDbContextAsync(CancellationToken.None);
        context.TournamentSettingNumberValues.AddRange(
            new TournamentSettingNumberValueEntity
            {
                TournamentId = tournament1Id,
                SettingId = 1,
                NumberValue = 100m
            },
            new TournamentSettingNumberValueEntity
            {
                TournamentId = tournament2Id,
                SettingId = 1,
                NumberValue = 200m
            });
        await context.SaveChangesAsync(CancellationToken.None);

        // Act
        var result1 = await repository.GetTournamentByIdAsync(tournament1Id, CancellationToken.None);
        var result2 = await repository.GetTournamentByIdAsync(tournament2Id, CancellationToken.None);

        // Assert
        Assert.NotNull(result1);
        Assert.NotNull(result2);
        Assert.Single(result1.NumberValues);
        Assert.Single(result2.NumberValues);
        Assert.Equal(100m, result1.NumberValues.First().NumberValue);
        Assert.Equal(200m, result2.NumberValues.First().NumberValue);
    }

    private async Task<long> CreateTournamentInContext(
        IDbContextFactory<MintDbContext> dbContextFactory,
        string name,
        TournamentStatus status,
        CancellationToken cancellationToken)
    {
        using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var tournament = new TournamentEntity
        {
            Name = name,
            Description = "Описание турнира",
            Status = status,
            StartedAt = DateTimeOffset.UtcNow
        };
        context.Tournaments.Add(tournament);
        await context.SaveChangesAsync(cancellationToken);
        return tournament.Id;
    }
}
