namespace Mint.Common.Contracts.UserInteractive.Tournaments;

/// <summary>
/// Represents the medal type awarded to tournament winners.
/// </summary>
public enum TournamentMedal
{
    /// <summary>
    /// No medal.
    /// </summary>
    None = 0,

    /// <summary>
    /// Gold medal (1st place).
    /// </summary>
    Gold = 1,

    /// <summary>
    /// Silver medal (2nd place).
    /// </summary>
    Silver = 2,

    /// <summary>
    /// Bronze medal (3rd place).
    /// </summary>
    Bronze = 3,

    /// <summary>
    /// Participant medal.
    /// </summary>
    Participant = 4
}
