using Microsoft.Extensions.DependencyInjection;
using Mint.App.Services.System.Bot.Handlers.Commands;
using Mint.Database.Entities.Bot.Commands.Repositories;
using Mint.Database.Entities.Users.Sessions.Repositories;
using Mint.UnitTests.AppServices.System.Fixtures.EntityFarmework;

namespace Mint.UnitTests.AppServices.System.Bot;

/// <summary>
/// Tests for <see cref="TournamentCommandHandler"/> using DI and EF Core in-memory.
/// </summary>
public class TournamentCommandHandlerTests : IClassFixture<TournamentCommandHandlerFixture>, IDisposable
{
    private readonly TournamentCommandHandlerFixture _fixture;
    private IServiceScope? _currentScope;

    /// <summary>
    /// Initializes a new instance of the <see cref="TournamentCommandHandlerTests"/> class.
    /// </summary>
    /// <param name="fixture">Test fixture.</param>
    public TournamentCommandHandlerTests(TournamentCommandHandlerFixture fixture)
    {
        _fixture = fixture;
    }

    #region HandleAsync - Happy Path

    /// <summary>
    /// Verifies that HandleAsync returns the tournament message with keyboard when active tournament exists.
    /// </summary>
    [Fact]
    public async Task HandleAsync_ValidUser_ReturnsCommandResultWithMessage()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCommandHandler>();
        var scenarioRepository = _currentScope.ServiceProvider.GetRequiredService<IScenarioRepository>();

        var user = TournamentCommandHandlerFixture.CreateTelegramUserFromDb(_currentScope, externalUserId: 1001);

        var scenario = await scenarioRepository.GetScenarioByNameAsync("tournaments", CancellationToken.None);
        Assert.NotNull(scenario);

        var step = await scenarioRepository.GetFirstStepByScenarioIdAsync(scenario.Id, CancellationToken.None);
        Assert.NotNull(step);

        // Act
        var result = await handler.HandleAsync(user, "tournaments", CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("🏆", result.Message);
        Assert.Contains("Декабрьский марафон", result.Message);
        Assert.Contains("Соревнования за звание лучшего прогнозиста месяца!", result.Message);
        Assert.Contains("500", result.Message);
        Assert.Contains("10", result.Message);
        Assert.Contains("Alice", result.Message);
        Assert.Contains("Bob", result.Message);
        Assert.Contains("Charlie", result.Message);
        Assert.NotNull(result.Keyboard);
        Assert.Single(result.Keyboard);
        Assert.Equal("🔙 Назад в меню", result.Keyboard[0].Caption);
        Assert.False(result.IsFinal);
        Assert.False(result.IsNewMessage);
    }

    #endregion

    #region HandleAsync - Null User

    /// <summary>
    /// Verifies that HandleAsync throws ArgumentNullException when user is null.
    /// </summary>
    [Fact]
    public async Task HandleAsync_NullUser_ThrowsArgumentNullException()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCommandHandler>();

        // Act & Assert
        await Assert.ThrowsAnyAsync<ArgumentNullException>(() => handler.HandleAsync(null!, "tournaments", CancellationToken.None));
    }

    #endregion

    #region HandleAsync - Session Creation

    /// <summary>
    /// Verifies that HandleAsync creates a session with correct parameters.
    /// </summary>
    [Fact]
    public async Task HandleAsync_CreatesSession_WithCorrectParameters()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCommandHandler>();
        var sessionRepository = _currentScope.ServiceProvider.GetRequiredService<IUserSessionRepository>();
        var scenarioRepository = _currentScope.ServiceProvider.GetRequiredService<IScenarioRepository>();

        var user = TournamentCommandHandlerFixture.CreateTelegramUserFromDb(_currentScope, externalUserId: 1001);

        var scenario = await scenarioRepository.GetScenarioByNameAsync("tournaments", CancellationToken.None);
        Assert.NotNull(scenario);

        var step = await scenarioRepository.GetFirstStepByScenarioIdAsync(scenario.Id, CancellationToken.None);
        Assert.NotNull(step);

        // Act
        await handler.HandleAsync(user, "tournaments", CancellationToken.None);

        // Assert
        var session = await sessionRepository.GetActiveSessionAsync(1001, CancellationToken.None);
        Assert.NotNull(session);
        Assert.Equal(scenario.Id, session.ScenarioId);
        Assert.Equal(step.Id, session.CurrentStepId);
    }

    #endregion

    #region HandleAsync - With Buttons

    /// <summary>
    /// Verifies that HandleAsync returns correct buttons for tournament step.
    /// </summary>
    [Fact]
    public async Task HandleAsync_WithButtons_ReturnsAllButtons()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCommandHandler>();
        var scenarioRepository = _currentScope.ServiceProvider.GetRequiredService<IScenarioRepository>();

        var user = TournamentCommandHandlerFixture.CreateTelegramUserFromDb(_currentScope, externalUserId: 1001);

        var scenario = await scenarioRepository.GetScenarioByNameAsync("tournaments", CancellationToken.None);
        Assert.NotNull(scenario);

        var step = await scenarioRepository.GetFirstStepByScenarioIdAsync(scenario.Id, CancellationToken.None);
        Assert.NotNull(step);

        var expectedButtons = await scenarioRepository.GetButtonsByStepIdAsync(step.Id, CancellationToken.None);

        // Act
        var result = await handler.HandleAsync(user, "tournaments", CancellationToken.None);

        // Assert
        Assert.NotNull(result.Keyboard);
        Assert.Equal(expectedButtons.Count, result.Keyboard.Count);
        Assert.Equal("🔙 Назад в меню", result.Keyboard[0].Caption);
    }

    #endregion

    #region HandleAsync - Progress Calculation

    /// <summary>
    /// Verifies that HandleAsync correctly calculates user progress percentage from EF Core data.
    /// User has 250 RP, tournament requires 500 points, so progress should be 50%.
    /// </summary>
    [Fact]
    public async Task HandleAsync_CalculatesProgressCorrectly()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCommandHandler>();

        var user = TournamentCommandHandlerFixture.CreateTelegramUserFromDb(_currentScope, externalUserId: 1001);

        // Act
        var result = await handler.HandleAsync(user, "tournaments", CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        // 250 / 500 = 50.0%
        Assert.Contains("50.0", result.Message);
    }

    #endregion

    #region HandleAsync - Top Users Ranking

    /// <summary>
    /// Verifies that top users are displayed in correct order by rank points (descending).
    /// Bob=500, Alice=250, Charlie=100.
    /// </summary>
    [Fact]
    public async Task HandleAsync_TopUsers_DisplayedInCorrectOrder()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCommandHandler>();

        var user = TournamentCommandHandlerFixture.CreateTelegramUserFromDb(_currentScope, externalUserId: 1001);

        // Act
        var result = await handler.HandleAsync(user, "tournaments", CancellationToken.None);

        // Assert
        Assert.NotNull(result);

        var bobIndex = result.Message.IndexOf("Bob", StringComparison.OrdinalIgnoreCase);
        var aliceIndex = result.Message.IndexOf("Alice", StringComparison.OrdinalIgnoreCase);
        var charlieIndex = result.Message.IndexOf("Charlie", StringComparison.OrdinalIgnoreCase);

        Assert.True(bobIndex >= 0, "Bob (500 RP) should be in the message");
        Assert.True(aliceIndex >= 0, "Alice (250 RP) should be in the message");
        Assert.True(charlieIndex >= 0, "Charlie (100 RP) should be in the message");

        // Bob has most points, so should appear first
        Assert.True(bobIndex < aliceIndex, "Bob (500 RP) should appear before Alice (250 RP)");
        Assert.True(aliceIndex < charlieIndex, "Alice (250 RP) should appear before Charlie (100 RP)");
    }

    #endregion

    #region HandleAsync - Top Users Count Uses WinnerPlaces Setting

    /// <summary>
    /// Verifies that top users count is taken from tournament WinnerPlaces setting (10),
    /// not from a hardcoded value.
    /// </summary>
    [Fact]
    public async Task HandleAsync_TopUsersCount_UsesWinnerPlacesSetting()
    {
        // Arrange
        _currentScope = _fixture.CreateScope();
        var handler = _currentScope.ServiceProvider.GetRequiredService<TournamentCommandHandler>();
        var scenarioRepository = _currentScope.ServiceProvider.GetRequiredService<IScenarioRepository>();

        var user = TournamentCommandHandlerFixture.CreateTelegramUserFromDb(_currentScope, externalUserId: 1001);

        var scenario = await scenarioRepository.GetScenarioByNameAsync("tournaments", CancellationToken.None);
        Assert.NotNull(scenario);
        var step = await scenarioRepository.GetFirstStepByScenarioIdAsync(scenario.Id, CancellationToken.None);

        // Act
        var result = await handler.HandleAsync(user, "tournaments", CancellationToken.None);

        // Assert
        Assert.NotNull(result);

        // WinnerPlaces is 10 in seed data, so message should contain "Топ 10:"
        Assert.Contains("Топ 10:", result.Message);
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
