using Mint.Database;
using Mint.Database.Entities.UserInteractive.Tournaments;
using Mint.Database.Entities.UserInteractive.Tournaments.Repositories;
using Mint.UnitTests.Database.Fixtures.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Mint.UnitTests.Database.Repositories;

/// <summary>
/// Tests for <see cref="TournamentRepository"/>
/// </summary>
public class TournamentRepositoryTests : IClassFixture<TournamentRepositoryFixture>
{
    private readonly TournamentRepositoryFixture _fixture;

    /// <summary>
    /// Initial constructor
    /// </summary>
    /// <param name="fixture">Repository fixture</param>
    public TournamentRepositoryTests(TournamentRepositoryFixture fixture)
    {
        ArgumentNullException.ThrowIfNull(fixture);
        _fixture = fixture;
    }

    /// <summary>
    /// Verifies that getting an active tournament when none exists returns null.
    /// </summary>
    [Fact]
    public async Task GetActiveTournamentAsync_NoActiveTournament_ReturnsNull()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        await _fixture.ResetAsync(CancellationToken.None);

        // Act
        var result = await repository.GetActiveTournamentAsync(CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    /// <summary>
    /// Verifies that getting an active tournament returns the active one.
    /// </summary>
    [Fact]
    public async Task GetActiveTournamentAsync_ActiveTournament_ReturnsTournament()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        await using var context = await dbContextFactory.CreateDbContextAsync(CancellationToken.None);
        context.Tournaments.Add(new TournamentEntity
        {
            Name = "Турнир 1",
            Description = "Описание",
            Status = TournamentStatus.Active,
            StartedAt = DateTimeOffset.UtcNow
        });
        await context.SaveChangesAsync(CancellationToken.None);

        // Act
        var result = await repository.GetActiveTournamentAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Турнир 1", result.Name);
        Assert.Equal(TournamentStatus.Active, result.Status);
    }

    /// <summary>
    /// Verifies that getting an active tournament excludes completed ones.
    /// </summary>
    [Fact]
    public async Task GetActiveTournamentAsync_CompletedTournament_Excluded()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        await using var context = await dbContextFactory.CreateDbContextAsync(CancellationToken.None);
        context.Tournaments.Add(new TournamentEntity
        {
            Name = "Завершённый",
            Description = "Описание",
            Status = TournamentStatus.Completed,
            StartedAt = DateTimeOffset.UtcNow.AddHours(-48),
            EndedAt = DateTimeOffset.UtcNow.AddHours(-24)
        });
        await context.SaveChangesAsync(CancellationToken.None);

        // Act
        var result = await repository.GetActiveTournamentAsync(CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    /// <summary>
    /// Verifies that getting a tournament by ID returns the correct tournament.
    /// </summary>
    [Fact]
    public async Task GetTournamentByIdAsync_ExistingTournament_ReturnsTournament()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Турнир 1", TournamentStatus.Active, CancellationToken.None);

        // Act
        var result = await repository.GetTournamentByIdAsync(tournamentId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Турнир 1", result.Name);
        Assert.Equal(TournamentStatus.Active, result.Status);
    }

    /// <summary>
    /// Verifies that getting a non-existent tournament returns null.
    /// </summary>
    [Fact]
    public async Task GetTournamentByIdAsync_NonExistentTournament_ReturnsNull()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();

        // Act
        var result = await repository.GetTournamentByIdAsync(long.MaxValue, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    /// <summary>
    /// Verifies that HasActiveTournamentAsync returns false when no active tournament exists.
    /// </summary>
    [Fact]
    public async Task HasActiveTournamentAsync_NoActiveTournament_ReturnsFalse()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        await _fixture.ResetAsync(CancellationToken.None);

        // Act
        var result = await repository.HasActiveTournamentAsync(CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    /// <summary>
    /// Verifies that HasActiveTournamentAsync returns true when active tournament exists.
    /// </summary>
    [Fact]
    public async Task HasActiveTournamentAsync_ActiveTournament_ReturnsTrue()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        await CreateTournamentInContext(dbContextFactory, "Турнир", TournamentStatus.Active, CancellationToken.None);

        // Act
        var result = await repository.HasActiveTournamentAsync(CancellationToken.None);

        // Assert
        Assert.True(result);
    }

    /// <summary>
    /// Verifies that HasActiveTournamentAsync returns false when only completed tournaments exist.
    /// </summary>
    [Fact]
    public async Task HasActiveTournamentAsync_CompletedTournament_ReturnsFalse()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        await CreateTournamentInContext(dbContextFactory, "Турнир", TournamentStatus.Completed, CancellationToken.None);

        // Act
        var result = await repository.HasActiveTournamentAsync(CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    /// <summary>
    /// Verifies that completing a tournament sets its status to Completed and sets EndedAt.
    /// </summary>
    [Fact]
    public async Task CompleteTournamentAsync_ActiveTournament_CompletesAndSetsEndedAt()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Турнир", TournamentStatus.Active, CancellationToken.None);

        // Act
        var result = await repository.CompleteTournamentAsync(tournamentId, CancellationToken.None);

        // Assert
        Assert.True(result);

        // Verify via DbContext
        using var scope2 = _fixture.ServiceProvider.CreateScope();
        var dbContext = scope2.ServiceProvider.GetRequiredService<MintDbContext>();
        var tournament = await dbContext.Tournaments.FindAsync(tournamentId);
        Assert.NotNull(tournament);
        Assert.Equal(TournamentStatus.Completed, tournament.Status);
        Assert.NotNull(tournament.EndedAt);
    }

    /// <summary>
    /// Verifies that completing a non-existent tournament returns false.
    /// </summary>
    [Fact]
    public async Task CompleteTournamentAsync_NonExistentTournament_ReturnsFalse()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();

        // Act
        var result = await repository.CompleteTournamentAsync(long.MaxValue, CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    /// <summary>
    /// Verifies that completing a tournament that is already completed returns false.
    /// </summary>
    [Fact]
    public async Task CompleteTournamentAsync_AlreadyCompletedTournament_ReturnsFalse()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Турнир", TournamentStatus.Completed, CancellationToken.None);

        // Act
        var result = await repository.CompleteTournamentAsync(tournamentId, CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    /// <summary>
    /// Verifies that completing a tournament preserves StartedAt.
    /// </summary>
    [Fact]
    public async Task CompleteTournamentAsync_PreservesStartedAt()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var startedAt = DateTimeOffset.UtcNow.AddHours(-24);
        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Турнир", TournamentStatus.Active, startedAt, CancellationToken.None);

        // Act
        await repository.CompleteTournamentAsync(tournamentId, CancellationToken.None);

        // Assert
        using var scope2 = _fixture.ServiceProvider.CreateScope();
        var dbContext = scope2.ServiceProvider.GetRequiredService<MintDbContext>();
        var tournament = await dbContext.Tournaments.FindAsync(tournamentId);
        Assert.NotNull(tournament);
        Assert.Equal(startedAt, tournament.StartedAt);
    }

    /// <summary>
    /// Verifies that getting tournament DTO includes all fields.
    /// </summary>
    [Fact]
    public async Task GetTournamentByIdAsync_IncludesAllFields()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        var startedAt = DateTimeOffset.UtcNow.AddHours(-48);
        var tournamentId = await CreateTournamentInContext(dbContextFactory, "Полный турнир", TournamentStatus.Completed, startedAt, CancellationToken.None);

        // Act
        var result = await repository.GetTournamentByIdAsync(tournamentId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Полный турнир", result.Name);
        Assert.Equal(TournamentStatus.Completed, result.Status);
        Assert.True(result.StartedAt > DateTimeOffset.MinValue);
        Assert.True(result.EndedAt > DateTimeOffset.MinValue);
    }

    /// <summary>
    /// Verifies that multiple tournaments can exist with different statuses.
    /// </summary>
    [Fact]
    public async Task GetActiveTournamentAsync_MultipleTournaments_ReturnsOnlyActive()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        using var context = await dbContextFactory.CreateDbContextAsync(CancellationToken.None);
        context.Tournaments.Add(new TournamentEntity
        {
            Name = "Активный",
            Description = "Описание турнира",
            Status = TournamentStatus.Active,
            StartedAt = DateTimeOffset.UtcNow
        });
        context.Tournaments.Add(new TournamentEntity
        {
            Name = "Завершённый",
            Description = "Описание турнира",
            Status = TournamentStatus.Completed,
            StartedAt = DateTimeOffset.UtcNow.AddHours(-48),
            EndedAt = DateTimeOffset.UtcNow.AddHours(-24)
        });
        context.Tournaments.Add(new TournamentEntity
        {
            Name = "Запланированный",
            Description = "Описание турнира",
            Status = TournamentStatus.Planned,
            StartedAt = DateTimeOffset.UtcNow.AddHours(24)
        });
        await context.SaveChangesAsync(CancellationToken.None);

        // Act
        var result = await repository.GetActiveTournamentAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Активный", result.Name);
    }

    /// <summary>
    /// Verifies that creating a tournament works correctly.
    /// </summary>
    [Fact]
    public async Task CreateTournamentAsync_CreatesTournament()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        await _fixture.ResetAsync(CancellationToken.None);

        // Act
        var tournamentId = await repository.CreateTournamentAsync("Тестовый турнир", "Описание", CancellationToken.None);

        // Assert
        Assert.True(tournamentId > 0);

        var tournament = await repository.GetTournamentByIdAsync(tournamentId, CancellationToken.None);
        Assert.NotNull(tournament);
        Assert.Equal("Тестовый турнир", tournament.Name);
        Assert.Equal("Описание", tournament.Description);
        Assert.Equal(TournamentStatus.Active, tournament.Status);
    }

    /// <summary>
    /// Verifies that creating a tournament when one already exists returns the existing one.
    /// </summary>
    [Fact]
    public async Task CreateTournamentAsync_ExistingTournament_ReturnsExisting()
    {
        // Arrange
        using var scope = _fixture.ServiceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITournamentRepository>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<MintDbContext>>();
        await _fixture.ResetAsync(CancellationToken.None);

        await CreateTournamentInContext(dbContextFactory, "Существующий", TournamentStatus.Active, CancellationToken.None);

        // Act
        var newTournamentId = await repository.CreateTournamentAsync("Новый", "Описание", CancellationToken.None);
        var existingTournament = await repository.GetActiveTournamentAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(existingTournament);
        Assert.Equal("Существующий", existingTournament.Name);
    }

    private async Task<long> CreateTournamentInContext(
        IDbContextFactory<MintDbContext> dbContextFactory,
        string name,
        TournamentStatus status,
        CancellationToken cancellationToken)
    {
        return await CreateTournamentInContext(dbContextFactory, name, status, DateTimeOffset.UtcNow, cancellationToken);
    }

    private async Task<long> CreateTournamentInContext(
        IDbContextFactory<MintDbContext> dbContextFactory,
        string name,
        TournamentStatus status,
        DateTimeOffset startedAt,
        CancellationToken cancellationToken)
    {
        using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var tournament = new TournamentEntity
        {
            Name = name,
            Description = "Описание турнира",
            Status = status,
            StartedAt = startedAt,
            EndedAt = status == TournamentStatus.Completed ? startedAt.AddHours(24) : null
        };
        context.Tournaments.Add(tournament);
        await context.SaveChangesAsync(cancellationToken);
        return tournament.Id;
    }
}
