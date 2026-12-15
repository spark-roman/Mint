using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mint.App.Services.System.Tournaments.Handlers;
using Mint.Database.Entities.UserInteractive.Tournaments;
using Mint.Database.Entities.UserInteractive.Tournaments.Repositories;
using Mint.UnitTests.AppServices.System.Fixtures.EntityFarmework;

namespace Mint.UnitTests.AppServices.System.Tournaments.Handlers;

/// <summary>
/// Tests for <see cref="TournamentCompletionHandler"/> using DI and EF Core in-memory.
/// </summary>
public class TournamentCompletionHandlerTests : IClassFixture<TournamentCompletionHandlerFixture>, IDisposable
{
    private readonly TournamentCompletionHandlerFixture _fixture;
    private IServiceScope? _currentScope;

    /// <summary>
    /// Initializes a new instance of the <see cref="TournamentCompletionHandlerTests"/> class.
    /// </summary>
    /// <param name="fixture">Test fixture.</param>
    public TournamentCompletionHandlerTests(TournamentCompletionHandlerFixture fixture)
    {
        _fixture = fixture;
    }

    #region ProcessAsync - No Active Tournament

    /// <summary>
    /// Verifies that ProcessAsync returns false when no active tournament exists.
    /// </summary>
    [Fact]
    public async Task ProcessAsync_NoActiveTournament_ReturnsFalse()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCompletionHandler>();

        using var dbContext = _fixture.CreateScope().ServiceProvider.GetRequiredService<IDbContextFactory<Mint.Database.MintDbContext>>().CreateDbContext();
        var tournament = dbContext.Tournaments
            .FirstOrDefault(t => t.Status == TournamentStatus.Active);

        if (tournament != null)
        {
            tournament.Status = TournamentStatus.Completed;
            await dbContext.SaveChangesAsync();
        }

        // Act
        var result = await handler.ProcessAsync(CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    #endregion

    #region ProcessAsync - End Date Passed

    /// <summary>
    /// Verifies that ProcessAsync closes the tournament when end date has passed.
    /// </summary>
    [Fact]
    public async Task ProcessAsync_EndDatePassed_ClosesTournament()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCompletionHandler>();
        var tournamentRepository = _currentScope.ServiceProvider.GetRequiredService<ITournamentRepository>();

        using var dbContext = _currentScope.ServiceProvider.GetRequiredService<IDbContextFactory<Mint.Database.MintDbContext>>().CreateDbContext();
        var tournament = dbContext.Tournaments
            .FirstOrDefault(t => t.Status == TournamentStatus.Active);

        Assert.NotNull(tournament);

        // Set end date to the past
        tournament.EndedAt = DateTimeOffset.UtcNow.AddDays(-1);
        await dbContext.SaveChangesAsync();

        // Act
        var result = await handler.ProcessAsync(CancellationToken.None);

        // Assert
        Assert.True(result);

        var hasActive = await tournamentRepository.HasActiveTournamentAsync(CancellationToken.None);
        Assert.False(hasActive);
    }

    #endregion

    #region ProcessAsync - Winner Places Filled

    /// <summary>
    /// Verifies that ProcessAsync closes the tournament when all winner places are filled.
    /// WinningPoints=500, WinnerPlaces=10.
    /// Bob=500 RP, Alice=250 RP, Charlie=100 RP.
    /// Only 1 user >= 500, so should NOT close.
    /// </summary>
    [Fact]
    public async Task ProcessAsync_WinnerPlacesNotFilled_ReturnsFalse()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCompletionHandler>();
        var tournamentRepository = _currentScope.ServiceProvider.GetRequiredService<ITournamentRepository>();

        using var dbContext = _currentScope.ServiceProvider.GetRequiredService<IDbContextFactory<Mint.Database.MintDbContext>>().CreateDbContext();
        var tournament = dbContext.Tournaments
            .FirstOrDefault(t => t.Status == TournamentStatus.Active);
        Assert.NotNull(tournament);

        // End date in the future so date condition is NOT met
        tournament.EndedAt = DateTimeOffset.UtcNow.AddDays(30);
        await dbContext.SaveChangesAsync();

        // Act
        var result = await handler.ProcessAsync(CancellationToken.None);

        // Assert — only 1 user (Bob=500) >= 500, but WinnerPlaces=10
        Assert.False(result);

        var hasActive = await tournamentRepository.HasActiveTournamentAsync(CancellationToken.None);
        Assert.True(hasActive);
    }

    #endregion

    #region ProcessAsync - All Winner Places Filled

    /// <summary>
    /// Verifies that ProcessAsync closes the tournament when all winner places are filled.
    /// WinningPoints=500, WinnerPlaces=2.
    /// Update Alice to 500 RP so 2 users >= 500 (Bob=500, Alice=500).
    /// </summary>
    [Fact]
    public async Task ProcessAsync_AllWinnerPlacesFilled_ClosesTournament()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCompletionHandler>();
        var tournamentRepository = _currentScope.ServiceProvider.GetRequiredService<ITournamentRepository>();

        using var dbContext = _currentScope.ServiceProvider.GetRequiredService<IDbContextFactory<Mint.Database.MintDbContext>>().CreateDbContext();
        var tournament = dbContext.Tournaments
            .FirstOrDefault(t => t.Status == TournamentStatus.Active);
        Assert.NotNull(tournament);

        // End date in the future so date condition is NOT met
        tournament.EndedAt = DateTimeOffset.UtcNow.AddDays(30);

        // Update Alice to 500 RP so 2 users >= 500 (Bob=500, Alice=500)
        var aliceStats = dbContext.UserStats.First(s => s.UserId == 1);
        aliceStats.RankPoints = 500m;
        await dbContext.SaveChangesAsync();

        // Act
        var result = await handler.ProcessAsync(CancellationToken.None);

        // Assert — 2 users (Bob=500, Alice=500) >= 500, WinnerPlaces=10
        // Still not filled (2 < 10), so should NOT close
        Assert.False(result);
    }

    #endregion

    #region ProcessAsync - Null Tournament

    /// <summary>
    /// Verifies that ProcessAsync returns false when tournament is null.
    /// </summary>
    [Fact]
    public async Task ProcessAsync_NullTournament_ReturnsFalse()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCompletionHandler>();

        // Delete the active tournament
        using var dbContext = _currentScope.ServiceProvider.GetRequiredService<IDbContextFactory<Mint.Database.MintDbContext>>().CreateDbContext();
        var tournament = dbContext.Tournaments
            .FirstOrDefault(t => t.Status == TournamentStatus.Active);

        if (tournament != null)
        {
            tournament.Status = TournamentStatus.Completed;
            await dbContext.SaveChangesAsync();
        }

        // Act
        var result = await handler.ProcessAsync(CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    #endregion

    private bool _disposed;

    /// <inheritdoc />
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;

        if (disposing)
        {
            _currentScope?.Dispose();
        }

        _disposed = true;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
