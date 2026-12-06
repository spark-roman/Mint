namespace Mint.Database.Entities.UserInteractive.Tournaments;

/// <summary>
/// Tournament status
/// </summary>
public enum TournamentStatus
{
    /// <summary>
    /// None (default)
    /// </summary>
    None = 0,

    /// <summary>
    /// Tournament is active
    /// </summary>
    Active = 1,

    /// <summary>
    /// Tournament is completed
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Tournament is planned
    /// </summary>
    Planned = 3
}
