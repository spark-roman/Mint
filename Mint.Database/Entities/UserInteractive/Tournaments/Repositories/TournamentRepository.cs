using Microsoft.EntityFrameworkCore;
using Mint.Common.Contracts.Mappers;
using Mint.Database.Entities.UserInteractive.Tournaments.Dto;

namespace Mint.Database.Entities.UserInteractive.Tournaments.Repositories;

/// <summary>
/// Repository for working with tournaments
/// </summary>
public class TournamentRepository(
    IDbEntityMapper<TournamentEntity, TournamentDto> tournamentMapper,
    IDbContextFactory<MintDbContext> dbContextFactory,
    TimeProvider timeProvider) : ITournamentRepository
{
    private readonly IDbEntityMapper<TournamentEntity, TournamentDto> _tournamentMapper = tournamentMapper ?? throw new ArgumentNullException(nameof(tournamentMapper));
    private readonly IDbContextFactory<MintDbContext> _dbContextFactory = dbContextFactory ?? throw new ArgumentNullException(nameof(dbContextFactory));
    private readonly TimeProvider _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));

    /// <inheritdoc/>
    public async Task<TournamentDto?> GetActiveTournamentAsync(CancellationToken cancellationToken)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var tournament = await context.Tournaments
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Status == TournamentStatus.Active, cancellationToken);

        return tournament is null ? null : _tournamentMapper.Map(tournament);
    }

    /// <inheritdoc/>
    public async Task<TournamentDto?> GetTournamentByIdAsync(long tournamentId, CancellationToken cancellationToken)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var tournament = await context.Tournaments
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tournamentId, cancellationToken);

        return tournament is null ? null : _tournamentMapper.Map(tournament);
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
}
