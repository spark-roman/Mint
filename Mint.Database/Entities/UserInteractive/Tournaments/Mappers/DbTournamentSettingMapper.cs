using Mint.Common.Contracts.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

/// <inheritdoc/>
public class DbTournamentSettingMapper : IDbEntityMapper<TournamentSettingEntity, TournamentSettingDto>
{
    /// <inheritdoc/>
    public TournamentSettingDto Map(TournamentSettingEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TournamentSettingDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Type = entity.Type
        };
    }
}
