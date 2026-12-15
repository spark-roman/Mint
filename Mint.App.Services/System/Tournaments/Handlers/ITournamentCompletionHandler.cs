namespace Mint.App.Services.System.Tournaments.Handlers;

/// <summary>
/// Handles tournament completion logic.
/// </summary>
public interface ITournamentCompletionHandler
{
    /// <summary>
    /// Processes active tournament: checks conditions and completes if met.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if tournament was completed, false otherwise.</returns>
    Task<bool> ProcessAsync(CancellationToken cancellationToken);
}
