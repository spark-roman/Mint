using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mint.Database.Entities.UserInteractive.Tournaments;

/// <summary>
/// Tournament setting date value — stores date values for a specific tournament and setting
/// </summary>
[Table("tournament_setting_date_values")]
public class TournamentSettingDateValueEntity
{
    /// <summary>
    /// Setting value ID
    /// </summary>
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>
    /// Tournament ID (foreign key)
    /// </summary>
    [Required]
    [Column("tournament_id")]
    public long TournamentId { get; set; }

    /// <summary>
    /// Tournament
    /// </summary>
    public virtual TournamentEntity Tournament { get; set; } = null!;

    /// <summary>
    /// Setting template ID (foreign key)
    /// </summary>
    [Required]
    [Column("setting_id")]
    public long SettingId { get; set; }

    /// <summary>
    /// Setting template
    /// </summary>
    public virtual TournamentSettingEntity Setting { get; set; } = null!;

    /// <summary>
    /// Date value
    /// </summary>
    [Column("date_value")]
    public DateTimeOffset DateValue { get; set; }
}
