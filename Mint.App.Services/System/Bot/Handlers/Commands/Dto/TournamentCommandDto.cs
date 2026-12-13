using Mint.App.Services.UserInteractive.Profiles.Dto;

namespace Mint.App.Services.System.Bot.Handlers.Commands.Dto;

/// <summary>
/// DTO for tournament command data
/// </summary>
public record TournamentCommandDto
{
    /// <summary>
    /// Tournament name
    /// </summary>
    public required string TournamentName { get; init; }

    /// <summary>
    /// Tournament description
    /// </summary>
    public required string TournamentDescription { get; init; }

    /// <summary>
    /// Winning points threshold
    /// </summary>
    public decimal WinningPoints { get; init; }

    /// <summary>
    /// Number of winner places
    /// </summary>
    public int WinnerPlaces { get; init; }

    /// <summary>
    /// Tournament end date formatted
    /// </summary>
    public required string EndDateText { get; init; }

    /// <summary>
    /// User current points
    /// </summary>
    public decimal UserPoints { get; init; }

    /// <summary>
    /// Progress percentage
    /// </summary>
    public decimal ProgressPercent { get; init; }

    /// <summary>
    /// Time left formatted
    /// </summary>
    public required string TimeLeftText { get; init; }

    /// <summary>
    /// Whether tournament exists
    /// </summary>
    public bool Exists { get; init; }

    /// <summary>
    /// Top users in the tournament
    /// </summary>
    public IReadOnlyCollection<LeaderboardEntryDto> TopUsers { get; init; } = [];
}
