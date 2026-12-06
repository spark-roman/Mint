using Mint.Common.Contracts.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

/// <inheritdoc/>
public class DbTournamentSettingNumberValueMapper : IDbEntityMapper<TournamentSettingNumberValueEntity, TournamentSettingNumberValueDto>
{
    /// <inheritdoc/>
    public TournamentSettingNumberValueDto Map(TournamentSettingNumberValueEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TournamentSettingNumberValueDto
        {
            Id = entity.Id,
            SettingId = entity.SettingId,
            NumberValue = entity.NumberValue
        };
    }
}
