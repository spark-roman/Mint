using Mint.Database.Entities.UserInteractive.Tournaments.Dto;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Repositories;

/// <summary>
/// Repository interface for working with tournaments
/// </summary>
public interface ITournamentRepository
{
    /// <summary>
    /// Get active tournament
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Active tournament DTO or null if not found</returns>
    Task<TournamentDto?> GetActiveTournamentAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Get tournament by ID
    /// </summary>
    /// <param name="tournamentId">Tournament ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tournament DTO or null if not found</returns>
    Task<TournamentDto?> GetTournamentByIdAsync(long tournamentId, CancellationToken cancellationToken);

    /// <summary>
    /// Check if there's an active tournament
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if active tournament exists</returns>
    Task<bool> HasActiveTournamentAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Complete the tournament
    /// </summary>
    /// <param name="tournamentId">Tournament ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if tournament was completed</returns>
    Task<bool> CompleteTournamentAsync(long tournamentId, CancellationToken cancellationToken);

    /// <summary>
    /// Create a new tournament with settings from ITournamentSettingsRepository
    /// </summary>
    /// <param name="name">Tournament name</param>
    /// <param name="description">Tournament description</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ID of the created tournament</returns>
    Task<long> CreateTournamentAsync(string name, string description, CancellationToken cancellationToken);
}
