using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mint.Database.Entities.UserInteractive.Tournaments;

/// <summary>
/// Tournament setting number value — stores numeric values for a specific tournament and setting
/// </summary>
[Table("tournament_setting_number_values")]
public class TournamentSettingNumberValueEntity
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
    /// Numeric value
    /// </summary>
    [Column("number_value")]
    public decimal NumberValue { get; set; }
}
