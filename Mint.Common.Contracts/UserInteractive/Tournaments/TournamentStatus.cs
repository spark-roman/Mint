namespace Mint.Common.Contracts.UserInteractive.Tournaments;

/// <summary>
/// Represents the status of a tournament.
/// </summary>
public enum TournamentStatus
{
    /// <summary>
    /// No status.
    /// </summary>
    None = 0,

    /// <summary>
    /// The tournament is planned.
    /// </summary>
    Planned = 1,

    /// <summary>
    /// The tournament is active.
    /// </summary>
    Active = 2,

    /// <summary>
    /// The tournament is completed.
    /// </summary>
    Completed = 3,

    /// <summary>
    /// The tournament is cancelled.
    /// </summary>
    Cancelled = 4
}
