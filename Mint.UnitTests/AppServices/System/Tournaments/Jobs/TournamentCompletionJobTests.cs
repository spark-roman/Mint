using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mint.App.Services.System.Tournaments.Handlers;
using Mint.App.Services.System.Tournaments.Jobs;
using Mint.Database.Entities.UserInteractive.Tournaments;
using Mint.Database.Entities.UserInteractive.Tournaments.Repositories;
using Mint.UnitTests.AppServices.System.Fixtures.EntityFarmework;

namespace Mint.UnitTests.AppServices.System.Tournaments.Jobs;

/// <summary>
/// Tests for <see cref="TournamentCompletionJob"/> and <see cref="TournamentCompletionHandler"/> using DI and EF Core in-memory.
/// </summary>
public class TournamentCompletionJobTests : IClassFixture<TournamentCompletionJobFixture>, IDisposable
{
    private readonly TournamentCompletionJobFixture _fixture;
    private IServiceScope? _currentScope;

    /// <summary>
    /// Initializes a new instance of the <see cref="TournamentCompletionJobTests"/> class.
    /// </summary>
    /// <param name="fixture">Test fixture.</param>
    public TournamentCompletionJobTests(TournamentCompletionJobFixture fixture)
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
        var handler = _currentScope.ServiceProvider.GetRequiredService<ITournamentCompletionHandler>();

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

    #region ProcessAsync - End Date Passed

    /// <summary>
    /// Verifies that ProcessAsync closes the tournament when end date has passed.
    /// </summary>
    [Fact]
    public async Task ProcessAsync_EndDatePassed_ClosesTournament()
    {
        // Arrange — use the SAME scope for handler, repository, and DB updates
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<ITournamentCompletionHandler>();
        var tournamentRepository = _currentScope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var factory = _currentScope.ServiceProvider.GetRequiredService<IDbContextFactory<Mint.Database.MintDbContext>>();

        using var dbContext = factory.CreateDbContext();
        var tournament = dbContext.Tournaments
            .FirstOrDefault(t => t.Status == TournamentStatus.Active);

        Assert.NotNull(tournament);

        // Set end date to the past
        tournament.EndedAt = DateTimeOffset.UtcNow.AddDays(-1);
        await dbContext.SaveChangesAsync();

        // Act
        var result = await handler.ProcessAsync(CancellationToken.None);

        // Assert — tournament should be closed
        Assert.True(result);
        var hasActive = await tournamentRepository.HasActiveTournamentAsync(CancellationToken.None);
        Assert.False(hasActive);
    }

    #endregion

    #region ProcessAsync - Neither Condition Met

    /// <summary>
    /// Verifies that ProcessAsync does not close the tournament when neither condition is met.
    /// End date is in the future and not enough users have reached winning points.
    /// </summary>
    [Fact]
    public async Task ProcessAsync_NeitherConditionMet_ReturnsFalse()
    {
        // Arrange — use the SAME scope for handler, repository, and DB updates
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<ITournamentCompletionHandler>();
        var tournamentRepository = _currentScope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var factory = _currentScope.ServiceProvider.GetRequiredService<IDbContextFactory<Mint.Database.MintDbContext>>();

        using var dbContext = factory.CreateDbContext();
        var tournament = dbContext.Tournaments
            .FirstOrDefault(t => t.Status == TournamentStatus.Active);
        Assert.NotNull(tournament);

        // End date in the future
        tournament.EndedAt = DateTimeOffset.UtcNow.AddDays(30);
        await dbContext.SaveChangesAsync();

        // Act
        var result = await handler.ProcessAsync(CancellationToken.None);

        // Assert — tournament should still be active
        Assert.False(result);
        var hasActive = await tournamentRepository.HasActiveTournamentAsync(CancellationToken.None);
        Assert.True(hasActive);
    }

    #endregion

    #region ProcessAsync - Winner Places Filled

    /// <summary>
    /// Verifies that ProcessAsync closes the tournament when all winner places are filled.
    /// WinningPoints=500, WinnerPlaces=2. Bob=500 RP, Alice=250 RP, Charlie=100 RP.
    /// We update Alice to 500 RP so 2 users >= 500, filling both places.
    /// </summary>
    [Fact]
    public async Task ProcessAsync_WinnerPlacesFilled_ClosesTournament()
    {
        // Arrange — use the SAME scope for handler, repository, and DB updates
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<ITournamentCompletionHandler>();
        var tournamentRepository = _currentScope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var factory = _currentScope.ServiceProvider.GetRequiredService<IDbContextFactory<Mint.Database.MintDbContext>>();

        using var dbContext = factory.CreateDbContext();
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

        // Assert — 2 users (Bob=500, Alice=500) >= 500, WinnerPlaces=2
        Assert.True(result);
        var hasActive = await tournamentRepository.HasActiveTournamentAsync(CancellationToken.None);
        Assert.False(hasActive);
    }

    #endregion

    #region Job - ExecuteAsync

    /// <summary>
    /// Verifies that the job calls the handler and returns correct count.
    /// </summary>
    [Fact]
    public async Task ExecuteAsync_CallsHandler_ReturnsCorrectCount()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var job = _currentScope.ServiceProvider.GetRequiredService<TournamentCompletionJob>();

        // Set end date to the past so job will complete the tournament
        using var dbContext = _currentScope.ServiceProvider.GetRequiredService<IDbContextFactory<Mint.Database.MintDbContext>>().CreateDbContext();
        var tournament = dbContext.Tournaments
            .FirstOrDefault(t => t.Status == TournamentStatus.Active);
        Assert.NotNull(tournament);
        tournament.EndedAt = DateTimeOffset.UtcNow.AddDays(-1);
        await dbContext.SaveChangesAsync();

        // Act
        await job.ExecuteAsync();

        // Assert — tournament should be completed
        var hasActive = await _currentScope.ServiceProvider.GetRequiredService<ITournamentRepository>()
            .HasActiveTournamentAsync(CancellationToken.None);
        Assert.False(hasActive);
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
