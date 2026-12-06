namespace Mint.Database.Entities.UserInteractive.Tournaments.Dto;

/// <summary>
/// DTO for tournament data
/// </summary>
public record TournamentDto
{
    /// <summary>
    /// Tournament ID
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Tournament name
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Tournament description
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Tournament status
    /// </summary>
    public TournamentStatus Status { get; init; }

    /// <summary>
    /// Tournament start timestamp
    /// </summary>
    public DateTimeOffset StartedAt { get; init; }

    /// <summary>
    /// Tournament end timestamp (nullable)
    /// </summary>
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// Number setting values
    /// </summary>
    public IReadOnlyCollection<TournamentSettingNumberValueDto> NumberValues { get; init; } = [];

    /// <summary>
    /// Date setting values
    /// </summary>
    public IReadOnlyCollection<TournamentSettingDateValueDto> DateValues { get; init; } = [];
}
