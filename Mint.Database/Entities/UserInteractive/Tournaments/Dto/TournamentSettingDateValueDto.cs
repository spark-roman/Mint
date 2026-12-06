namespace Mint.Database.Entities.UserInteractive.Tournaments.Dto;

/// <summary>
/// DTO for tournament setting date value
/// </summary>
public record TournamentSettingDateValueDto
{
    /// <summary>
    /// Setting value ID
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Setting template ID
    /// </summary>
    public long SettingId { get; init; }

    /// <summary>
    /// Date value
    /// </summary>
    public DateTimeOffset DateValue { get; init; }
}
