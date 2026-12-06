using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mint.Database.Entities.UserInteractive.Tournaments;

/// <summary>
/// Tournament setting template — defines available settings with their types
/// Serves as a blueprint for tournament-specific settings
/// </summary>
[Table("tournament_settings")]
public class TournamentSettingEntity
{
    /// <summary>
    /// Setting template ID
    /// </summary>
    [Key]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// Setting name (key) — unique identifier for the setting
    /// </summary>
    [Required]
    [StringLength(100)]
    [Column("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Setting description
    /// </summary>
    [StringLength(500)]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Setting type: Number or Date
    /// </summary>
    [Required]
    [Column("type")]
    public TournamentSettingType Type { get; set; }
}

/// <summary>
/// Type of tournament setting value
/// </summary>
public enum TournamentSettingType
{
    /// <summary>
    /// None (default)
    /// </summary>
    None = 0,

    /// <summary>
    /// Numeric value (e.g., winning points, winner places)
    /// </summary>
    Number = 1,

    /// <summary>
    /// Date value (e.g., tournament end date)
    /// </summary>
    Date = 2
}
