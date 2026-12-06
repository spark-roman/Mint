using Mint.Common.Contracts.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;

#nullable disable warnings
#pragma warning disable CA1822

namespace Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

/// <inheritdoc/>
public class DbTournamentWithSettingsMapper(
    IDbEntityMapper<TournamentSettingNumberValueEntity, TournamentSettingNumberValueDto> numberValueMapper,
    IDbEntityMapper<TournamentSettingDateValueEntity, TournamentSettingDateValueDto> dateValueMapper) : IDbTournamentWithSettingsMapper
{
    /// <inheritdoc/>
    public TournamentDto Map(TournamentEntity tournament, IReadOnlyCollection<TournamentSettingNumberValueEntity> numberValues, IReadOnlyCollection<TournamentSettingDateValueEntity> dateValues)
    {
        ArgumentNullException.ThrowIfNull(tournament);

        var numberDtos = numberValues.Select(numberValueMapper.Map).ToList();
        var dateDtos = dateValues.Select(dateValueMapper.Map).ToList();

        return new TournamentDto
        {
            Id = tournament.Id,
            Name = tournament.Name,
            Description = tournament.Description,
            Status = tournament.Status,
            StartedAt = tournament.StartedAt,
            EndedAt = tournament.EndedAt,
            NumberValues = numberDtos,
            DateValues = dateDtos
        };
    }
}
#pragma warning restore CA1822
