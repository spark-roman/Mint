using System.Collections.Generic;
using System.Linq;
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

        var initializer = new TournamentInitializer();

        modelBuilder.Entity<TournamentSettingEntity>().HasData(initializer.Settings);

        modelBuilder.Entity<TournamentEntity>().HasData(initializer.Tournaments);

        modelBuilder.Entity<TournamentSettingNumberValueEntity>().HasData(initializer.NumberValues.Select(v => new
        {
            v.Id,
            v.TournamentId,
            v.SettingId,
            v.NumberValue
        }));

        modelBuilder.Entity<TournamentSettingDateValueEntity>().HasData(initializer.DateValues.Select(v => new
        {
            v.Id,
            v.TournamentId,
            v.SettingId,
            v.DateValue
        }));
    }
}
