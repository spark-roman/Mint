using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;
using Mint.Database.Entities.UserInteractive.Tournaments.Mappers;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Repositories;

/// <summary>
/// Repository for working with tournaments
/// </summary>
public class TournamentRepository(
    DbTournamentMapper tournamentMapper,
    IDbContextFactory<MintDbContext> dbContextFactory,
    TimeProvider timeProvider) : ITournamentRepository
{
    private readonly DbTournamentMapper _tournamentMapper = tournamentMapper ?? throw new ArgumentNullException(nameof(tournamentMapper));
    private readonly IDbContextFactory<MintDbContext> _dbContextFactory = dbContextFactory ?? throw new ArgumentNullException(nameof(dbContextFactory));
    private readonly TimeProvider _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));

    /// <inheritdoc/>
    public async Task<TournamentDto?> GetActiveTournamentAsync(CancellationToken cancellationToken)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await GetTournamentWithSettingsAsync(context, t => t.Status == TournamentStatus.Active, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<TournamentDto?> GetTournamentByIdAsync(long tournamentId, CancellationToken cancellationToken)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await GetTournamentWithSettingsAsync(context, t => t.Id == tournamentId, cancellationToken);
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
    /// Gets tournament with settings using LEFT JOIN in a single query
    /// </summary>
    private async Task<TournamentDto?> GetTournamentWithSettingsAsync(
        MintDbContext context,
        Expression<Func<TournamentEntity, bool>> predicate,
        CancellationToken cancellationToken)
    {
        var query = from t in context.Tournaments.Where(predicate)
                    join nv in context.TournamentSettingNumberValues
                        on t.Id equals nv.TournamentId into groupingNumberValue
                    from nv in groupingNumberValue.DefaultIfEmpty()
                    join dv in context.TournamentSettingDateValues
                        on t.Id equals dv.TournamentId into groupingDateValue
                    from dv in groupingDateValue.DefaultIfEmpty()
                    select new { tournament = t, nv, dv };

        var rows = await query.ToListAsync(cancellationToken);

        if (rows.Count == 0)
        {
            return null;
        }

        var first = rows.First();
        var tournament = first.tournament;

        var numberValues = rows
            .Where(r => r.nv != null)
            .Select(r => r.nv!)
            .DistinctBy(r => r.Id)
            .ToList();

        var dateValues = rows
            .Where(r => r.dv != null)
            .Select(r => r.dv!)
            .DistinctBy(r => r.Id)
            .ToList();

        return _tournamentMapper.Map(tournament, numberValues, dateValues);
    }
}
