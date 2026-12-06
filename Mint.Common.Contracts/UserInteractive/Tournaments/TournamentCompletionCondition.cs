namespace Mint.Common.Contracts.UserInteractive.Tournaments;

/// <summary>
/// Represents the type of tournament completion condition.
/// </summary>
public enum TournamentCompletionCondition
{
    /// <summary>
    /// No condition.
    /// </summary>
    None = 0,

    /// <summary>
    /// Tournament ends when a player reaches the specified points threshold.
    /// </summary>
    Points = 1,

    /// <summary>
    /// Tournament ends on a specified date.
    /// </summary>
    Date = 2
}
