using System.Collections.ObjectModel;
using Mint.Database.Entities.UserInteractive.Tournaments;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Initializers;

/// <summary>
/// Initializes the tournament settings templates and sample data for the database.
/// Seeds the available setting types (winning points, winner places, end date),
/// a sample tournament, and its setting values.
/// </summary>
public class TournamentInitializer
{
    private readonly List<TournamentSettingEntity> _settings =
    [
        new TournamentSettingEntity
        {
            Id = 1,
            Name = "WinningPoints",
            Description = "Points threshold to complete the tournament",
            Type = TournamentSettingType.Number
        },
        new TournamentSettingEntity
        {
            Id = 2,
            Name = "WinnerPlaces",
            Description = "Number of winner places to calculate",
            Type = TournamentSettingType.Number
        },
        new TournamentSettingEntity
        {
            Id = 3,
            Name = "EndDate",
            Description = "Tournament end date (used when completion condition is Date)",
            Type = TournamentSettingType.Date
        }
    ];

    private readonly List<TournamentEntity> _tournaments =
    [
        new TournamentEntity
        {
            Id = 1,
            Name = "Тестовый турнир",
            Description = "Тестовый турнир для демонстрации",
            Status = TournamentStatus.Active,
            StartedAt = DateTimeOffset.UtcNow.AddDays(-7)
        }
    ];

    private readonly List<TournamentSettingNumberValueEntity> _numberValues =
    [
        new TournamentSettingNumberValueEntity
        {
            Id = 1,
            TournamentId = 1,
            SettingId = 1,
            NumberValue = 1000m
        },
        new TournamentSettingNumberValueEntity
        {
            Id = 2,
            TournamentId = 1,
            SettingId = 2,
            NumberValue = 10m
        }
    ];

    private readonly List<TournamentSettingDateValueEntity> _dateValues =
    [
        new TournamentSettingDateValueEntity
        {
            Id = 1,
            TournamentId = 1,
            SettingId = 3,
            DateValue = DateTimeOffset.UtcNow.AddDays(30)
        }
    ];

    /// <summary>
    /// Returns the list of seed tournament settings.
    /// </summary>
    public ReadOnlyCollection<TournamentSettingEntity> Settings =>
        new(_settings);

    /// <summary>
    /// Returns the list of seed tournaments.
    /// </summary>
    public ReadOnlyCollection<TournamentEntity> Tournaments =>
        new(_tournaments);

    /// <summary>
    /// Returns the list of seed number setting values.
    /// </summary>
    public ReadOnlyCollection<TournamentSettingNumberValueEntity> NumberValues =>
        new(_numberValues);

    /// <summary>
    /// Returns the list of seed date setting values.
    /// </summary>
    public ReadOnlyCollection<TournamentSettingDateValueEntity> DateValues =>
        new(_dateValues);
}
