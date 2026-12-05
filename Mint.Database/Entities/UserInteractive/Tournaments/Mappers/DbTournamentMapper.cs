using Mint.Common.Contracts.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

/// <inheritdoc/>
public class DbTournamentMapper : IDbEntityMapper<TournamentEntity, TournamentDto>
{
    /// <inheritdoc/>
    public TournamentDto Map(TournamentEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TournamentDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Status = entity.Status,
            StartedAt = entity.StartedAt,
            EndedAt = entity.EndedAt
        };
    }
}
