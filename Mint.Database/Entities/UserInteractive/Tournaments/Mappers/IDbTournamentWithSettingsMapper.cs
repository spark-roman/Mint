using Mint.Database.Entities.UserInteractive.Tournaments.Dto;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

/// <summary>
/// Maps tournament entity with its setting values to DTO
/// </summary>
public interface IDbTournamentWithSettingsMapper
{
    /// <summary>
    /// Maps tournament entity with settings to DTO
    /// </summary>
    TournamentDto Map(TournamentEntity tournament, IReadOnlyCollection<TournamentSettingNumberValueEntity> numberValues, IReadOnlyCollection<TournamentSettingDateValueEntity> dateValues);
}
