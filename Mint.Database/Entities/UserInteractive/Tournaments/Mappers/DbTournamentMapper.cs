using Mint.Common.Contracts.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

/// <summary>
/// Maps tournament entity with settings to DTO
/// </summary>
public class DbTournamentMapper
{
    private readonly IDbEntityMapper<TournamentSettingNumberValueEntity, TournamentSettingNumberValueDto> _numberValueMapper;
    private readonly IDbEntityMapper<TournamentSettingDateValueEntity, TournamentSettingDateValueDto> _dateValueMapper;

    /// <summary>
    /// Constructor
    /// </summary>
    public DbTournamentMapper(
        IDbEntityMapper<TournamentSettingNumberValueEntity, TournamentSettingNumberValueDto> numberValueMapper,
        IDbEntityMapper<TournamentSettingDateValueEntity, TournamentSettingDateValueDto> dateValueMapper)
    {
        _numberValueMapper = numberValueMapper ?? throw new ArgumentNullException(nameof(numberValueMapper));
        _dateValueMapper = dateValueMapper ?? throw new ArgumentNullException(nameof(dateValueMapper));
    }

    /// <summary>
    /// Maps tournament entity with settings to DTO
    /// </summary>
    public TournamentDto Map(TournamentEntity entity, IReadOnlyCollection<TournamentSettingNumberValueEntity> numberValues, IReadOnlyCollection<TournamentSettingDateValueEntity> dateValues)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TournamentDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Status = entity.Status,
            StartedAt = entity.StartedAt,
            EndedAt = entity.EndedAt,
            NumberValues = numberValues.Select(_numberValueMapper.Map).ToList(),
            DateValues = dateValues.Select(_dateValueMapper.Map).ToList()
        };
    }
}
