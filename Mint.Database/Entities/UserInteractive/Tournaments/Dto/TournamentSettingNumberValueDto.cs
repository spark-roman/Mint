namespace Mint.Database.Entities.UserInteractive.Tournaments.Dto;

/// <summary>
/// DTO for tournament setting number value
/// </summary>
public record TournamentSettingNumberValueDto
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
    /// Numeric value
    /// </summary>
    public decimal NumberValue { get; init; }
}
