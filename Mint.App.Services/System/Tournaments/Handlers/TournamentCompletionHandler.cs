using System.Linq;
using Microsoft.Extensions.Logging;
using Mint.Common.Contracts.Tournaments;
using Mint.Database.Entities.UserInteractive.Stats.Repositories;
using Mint.Database.Entities.UserInteractive.Tournaments.Repositories;

namespace Mint.App.Services.System.Tournaments.Handlers;

/// <inheritdoc cref="ITournamentCompletionHandler"/>
public sealed class TournamentCompletionHandler(
    ITournamentRepository tournamentRepository,
    IUserStatsRepository statsRepository,
    ILogger<TournamentCompletionHandler> logger) : ITournamentCompletionHandler
{
    private readonly ITournamentRepository _tournamentRepository = tournamentRepository
        ?? throw new ArgumentNullException(nameof(tournamentRepository));

    private readonly IUserStatsRepository _statsRepository = statsRepository
        ?? throw new ArgumentNullException(nameof(statsRepository));

    private readonly ILogger<TournamentCompletionHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    /// <inheritdoc />
    public async Task<bool> ProcessAsync(CancellationToken cancellationToken)
    {
        var tournament = await _tournamentRepository.GetActiveTournamentAsync(cancellationToken);

        if (tournament is null)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("No active tournament found");
            }

            return false;
        }

        var shouldClose = await CheckCompletionConditionsAsync(tournament, cancellationToken);

        if (shouldClose)
        {
            var completed = await _tournamentRepository.CompleteTournamentAsync(tournament.Id, cancellationToken);

            if (completed && _logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Tournament '{TournamentName}' (Id={TournamentId}) completed", tournament.Name, tournament.Id);
            }

            return completed;
        }

        return false;
    }

    /// <summary>
    /// Checks if the tournament meets any completion condition (OR logic).
    /// </summary>
    private async Task<bool> CheckCompletionConditionsAsync(
        Database.Entities.UserInteractive.Tournaments.Dto.TournamentDto tournament,
        CancellationToken cancellationToken)
    {
        // Condition 1: End date has passed
        if (tournament.DateValues.FirstOrDefault(v => v.SettingId == TournamentSettingsConstants.EndDateSettingId)?.DateValue is { } endDate
            && endDate <= DateTimeOffset.UtcNow)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Tournament '{TournamentName}' end date has passed", tournament.Name);
            }

            return true;
        }

        // Condition 2: All winner places are filled
        var winningPoints = tournament.NumberValues.FirstOrDefault(v => v.SettingId == TournamentSettingsConstants.WinningPointsSettingId)?.NumberValue ?? 0m;
        var winnerPlaces = (int)(tournament.NumberValues.FirstOrDefault(v => v.SettingId == TournamentSettingsConstants.WinnerPlacesSettingId)?.NumberValue ?? 0);

        if (winnerPlaces > 0)
        {
            var filledPlaces = await GetFilledPlacesAsync(winningPoints, cancellationToken);

            if (filledPlaces >= winnerPlaces)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation(
                        "Tournament '{TournamentName}' all {FilledPlaces}/{WinnerPlaces} places filled",
                        tournament.Name, filledPlaces, winnerPlaces);
                }

                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the number of users who have reached the winning points threshold.
    /// </summary>
    private async Task<int> GetFilledPlacesAsync(decimal winningPoints, CancellationToken cancellationToken)
    {
        if (winningPoints <= 0)
        {
            return 0;
        }

        var topStats = await _statsRepository.GetTopStatsByUserIdAsync(1000, cancellationToken);

        return topStats.Count(s => s.RankPoints >= winningPoints);
    }
}
