using Mint.Common.Contracts.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

/// <inheritdoc/>
public class DbTournamentSettingDateValueMapper : IDbEntityMapper<TournamentSettingDateValueEntity, TournamentSettingDateValueDto>
{
    /// <inheritdoc/>
    public TournamentSettingDateValueDto Map(TournamentSettingDateValueEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TournamentSettingDateValueDto
        {
            Id = entity.Id,
            SettingId = entity.SettingId,
            DateValue = entity.DateValue
        };
    }
}
