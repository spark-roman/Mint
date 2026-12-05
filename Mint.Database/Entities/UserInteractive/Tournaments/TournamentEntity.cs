using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mint.Database.Entities.UserInteractive.Tournaments;

/// <summary>
/// Tournament entity representing a competitive season between users
/// </summary>
[Table("tournaments")]
public class TournamentEntity
{
    /// <summary>
    /// Tournament ID
    /// </summary>
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>
    /// Tournament name
    /// </summary>
    [Required]
    [StringLength(200)]
    [Column("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Tournament description
    /// </summary>
    [StringLength(2000)]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Tournament status
    /// </summary>
    [Required]
    [Column("status")]
    public TournamentStatus Status { get; set; }

    /// <summary>
    /// Tournament start timestamp
    /// </summary>
    [Required]
    [Column("started_at")]
    public DateTimeOffset StartedAt { get; set; }

    /// <summary>
    /// Tournament end timestamp (nullable)
    /// </summary>
    [Column("ended_at")]
    public DateTimeOffset? EndedAt { get; set; }
}
