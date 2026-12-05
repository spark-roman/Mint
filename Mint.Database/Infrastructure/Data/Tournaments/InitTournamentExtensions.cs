using Microsoft.EntityFrameworkCore;
using Mint.Database.Entities.UserInteractive.Tournaments;
using Mint.Database.Entities.UserInteractive.Tournaments.Initializers;

namespace Mint.Database.Infrastructure.Data.Tournaments;

/// <summary>
/// Extension methods for initializing tournament data.
/// </summary>
public static class InitTournamentExtensions
{
    /// <summary>
    /// Initializes tournament data in the database.
    /// </summary>
    /// <param name="modelBuilder">Model builder.</param>
    public static void InitTournamentData(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.Entity<TournamentEntity>().HasData(new TournamentInitializer().Get());
    }
}
