using Microsoft.EntityFrameworkCore;
using Mint.Common.Contracts.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;
using Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Repositories;

/// <summary>
/// Repository for working with tournaments
/// </summary>
public class TournamentRepository(
    IDbTournamentWithSettingsMapper tournamentWithSettingsMapper,
    IDbContextFactory<MintDbContext> dbContextFactory,
    TimeProvider timeProvider) : ITournamentRepository
{
    private readonly IDbTournamentWithSettingsMapper _tournamentWithSettingsMapper = tournamentWithSettingsMapper ?? throw new ArgumentNullException(nameof(tournamentWithSettingsMapper));
    private readonly IDbContextFactory<MintDbContext> _dbContextFactory = dbContextFactory ?? throw new ArgumentNullException(nameof(dbContextFactory));
    private readonly TimeProvider _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));

    /// <inheritdoc/>
    public async Task<TournamentDto?> GetActiveTournamentAsync(CancellationToken cancellationToken)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var tournament = await context.Tournaments
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Status == TournamentStatus.Active, cancellationToken);

        return tournament is null ? null : await MapWithSettingsAsync(context, tournament, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<TournamentDto?> GetTournamentByIdAsync(long tournamentId, CancellationToken cancellationToken)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var tournament = await context.Tournaments
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tournamentId, cancellationToken);

        return tournament is null ? null : await MapWithSettingsAsync(context, tournament, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> HasActiveTournamentAsync(CancellationToken cancellationToken)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Tournaments
            .AnyAsync(t => t.Status == TournamentStatus.Active, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> CompleteTournamentAsync(long tournamentId, CancellationToken cancellationToken)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        if (context.Database.IsInMemory())
        {
            var tournament = await context.Tournaments
                .FirstOrDefaultAsync(t => t.Id == tournamentId && t.Status == TournamentStatus.Active, cancellationToken);

            if (tournament is null)
            {
                return false;
            }

            tournament.Status = TournamentStatus.Completed;
            tournament.EndedAt = _timeProvider.GetUtcNow();

            await context.SaveChangesAsync(cancellationToken);
            
            return true;
        }

        var updated = await context.Tournaments
            .Where(t => t.Id == tournamentId && t.Status == TournamentStatus.Active)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.Status, TournamentStatus.Completed)
                .SetProperty(t => t.EndedAt, _timeProvider.GetUtcNow()),
                cancellationToken);

        return updated > 0;
    }

    /// <inheritdoc/>
    public async Task<long> CreateTournamentAsync(string name, string description, CancellationToken cancellationToken)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var tournament = new TournamentEntity
        {
            Name = name,
            Description = description,
            Status = TournamentStatus.Active,
            StartedAt = _timeProvider.GetUtcNow()
        };

        context.Tournaments.Add(tournament);
        await context.SaveChangesAsync(cancellationToken);

        return tournament.Id;
    }

    /// <summary>
    /// Maps tournament entity with its setting values to DTO
    /// </summary>
    private async Task<TournamentDto> MapWithSettingsAsync(MintDbContext context, TournamentEntity tournament, CancellationToken cancellationToken)
    {
        var numberValues = await context.TournamentSettingNumberValues
            .AsNoTracking()
            .Where(v => v.TournamentId == tournament.Id)
            .ToListAsync(cancellationToken);

        var dateValues = await context.TournamentSettingDateValues
            .AsNoTracking()
            .Where(v => v.TournamentId == tournament.Id)
            .ToListAsync(cancellationToken);

        return _tournamentWithSettingsMapper.Map(tournament, numberValues, dateValues);
    }
}
