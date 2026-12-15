namespace Mint.App.Services.System.Tournaments.Jobs;

/// <summary>
/// Job for checking and closing tournaments that meet completion conditions.
/// </summary>
public interface ITournamentCompletionJob
{
    /// <summary>
    /// Executes the tournament completion check.
    /// </summary>
    Task ExecuteAsync();
}
