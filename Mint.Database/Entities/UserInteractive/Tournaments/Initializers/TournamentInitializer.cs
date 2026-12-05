using System.Collections.ObjectModel;
using Mint.Database.Entities.UserInteractive.Tournaments;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Initializers;

/// <summary>
/// Initializes the tournament data for the database.
/// </summary>
public class TournamentInitializer
{
    private readonly List<TournamentEntity> _tournaments =
    [
        new TournamentEntity
        {
            Id = 1,
            Name = "Турнир \"Тестовый\"",
            Description = "Соревнование между игроками",
            Status = TournamentStatus.Active,
            StartedAt = DateTimeOffset.UtcNow
        }
    ];

    /// <summary>
    /// Returns the list of seed tournaments.
    /// </summary>
    public ReadOnlyCollection<TournamentEntity> Get()
    {
        return new ReadOnlyCollection<TournamentEntity>(_tournaments);
    }
}
