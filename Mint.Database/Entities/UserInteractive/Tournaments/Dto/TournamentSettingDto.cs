using Mint.Common.Contracts.UserInteractive.Tournaments;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Dto;

/// <summary>
/// DTO for tournament setting template
/// </summary>
public record TournamentSettingDto
{
    /// <summary>
    /// Setting template ID
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Setting name (key)
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Setting description
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Setting type: Number or Date
    /// </summary>
    public TournamentSettingType Type { get; init; }
}
