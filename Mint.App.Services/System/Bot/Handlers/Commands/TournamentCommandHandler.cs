using System.Globalization;
using System.Linq;
using Microsoft.Extensions.Logging;
using Mint.App.Services.System.Bot.Dto;
using Mint.App.Services.System.Bot.Handlers.Commands.Dto;
using Mint.App.Services.System.Bot.Handlers.Messages;
using Mint.App.Services.UserInteractive.Profiles.Dto;
using Mint.App.Services.UserInteractive.Profiles.Handlers;
using Mint.Common.Contracts.Bot.Commands;
using Mint.Common.Contracts.Tournaments;
using Mint.Common.Contracts.Users;
using Mint.Database.Entities.Bot.Commands.Repositories;
using Mint.Database.Entities.UserInteractive.Stats.Repositories;
using Mint.Database.Entities.Users.Sessions.Repositories;
using Mint.Database.Entities.UserInteractive.Tournaments.Repositories;
using Telegram.Bot.Types;

namespace Mint.App.Services.System.Bot.Handlers.Commands;

/// <inheritdoc cref="ICommandHandler"/>
public sealed class TournamentCommandHandler(
    IScenarioRepository scenarioRepository,
    IUserSessionRepository sessionRepository,
    IMessageFormatter messageFormatter,
    IUserProfilesHandler profileHandler,
    ITournamentRepository tournamentRepository,
    IUserStatsRepository statsRepository,
    ILogger<TournamentCommandHandler> logger) : ICommandHandler
{
    private readonly IScenarioRepository _scenarioRepository = scenarioRepository
        ?? throw new ArgumentNullException(nameof(scenarioRepository));

    private readonly IUserSessionRepository _sessionRepository = sessionRepository
        ?? throw new ArgumentNullException(nameof(sessionRepository));

    private readonly IMessageFormatter _messageFormatter = messageFormatter
        ?? throw new ArgumentNullException(nameof(messageFormatter));

    private readonly IUserProfilesHandler _profileHandler = profileHandler
        ?? throw new ArgumentNullException(nameof(profileHandler));

    private readonly ITournamentRepository _tournamentRepository = tournamentRepository
        ?? throw new ArgumentNullException(nameof(tournamentRepository));

    private readonly IUserStatsRepository _statsRepository = statsRepository
        ?? throw new ArgumentNullException(nameof(statsRepository));

    private readonly ILogger<TournamentCommandHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    /// <inheritdoc />
    public async Task<CommandResult> HandleAsync(User tgUser, string inputData, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tgUser);

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Tournament command for user {UserId}", tgUser.Id);
        }

        var scenario = await _scenarioRepository.GetScenarioByNameAsync("tournaments", cancellationToken);
        if (scenario is null)
        {
            return new CommandResult
            {
                Message = "❌ Ошибка: сценарий 'tournaments' не найден",
                IsFinal = true
            };
        }

        var step = await _scenarioRepository.GetFirstStepByScenarioIdAsync(scenario.Id, cancellationToken);
        if (step is null)
        {
            return new CommandResult
            {
                Message = "❌ Ошибка: первый шаг не найден",
                IsFinal = true
            };
        }

        await _sessionRepository.CreateOrUpdateSessionAsync(
            tgUser.Id,
            scenario.Id,
            step.Id,
            "{}",
            cancellationToken);

        var profile = await _profileHandler.GetProfileAsync(tgUser.Id, AuthSystem.Tg, cancellationToken);
        var tournament = await _tournamentRepository.GetActiveTournamentAsync(cancellationToken);

        var winningPoints = tournament?.NumberValues.FirstOrDefault(v => v.SettingId == TournamentSettingsConstants.WinningPointsSettingId)?.NumberValue ?? 0m;
        var winnerPlaces = (int)(tournament?.NumberValues.FirstOrDefault(v => v.SettingId == TournamentSettingsConstants.WinnerPlacesSettingId)?.NumberValue ?? 0);
        var endDate = tournament?.DateValues.FirstOrDefault(v => v.SettingId == TournamentSettingsConstants.EndDateSettingId)?.DateValue;

        var userPoints = profile?.RankPoints ?? 0;
        var progressPercent = winningPoints > 0 ? Math.Round((decimal)userPoints / winningPoints * 100, 1) : 0m;

        var timeLeft = endDate.HasValue && endDate.Value > DateTimeOffset.UtcNow
            ? endDate.Value - DateTimeOffset.UtcNow
            : TimeSpan.Zero;

        var timeLeftText = timeLeft.TotalDays > 0
            ? $"{(int)timeLeft.TotalDays} дн. {timeLeft.Hours} ч."
            : "Скоро завершится";

        var endDateText = endDate.HasValue
            ? endDate.Value.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)
            : "Не указана";

        var topUsers = await GetTopUsersAsync(winnerPlaces, cancellationToken);

        var tournamentData = new TournamentCommandDto
        {
            TournamentName = tournament?.Name ?? string.Empty,
            TournamentDescription = tournament?.Description ?? string.Empty,
            WinningPoints = winningPoints,
            WinnerPlaces = winnerPlaces,
            EndDateText = endDateText,
            UserPoints = userPoints,
            ProgressPercent = progressPercent,
            TimeLeftText = timeLeftText,
            Exists = tournament is not null,
            TopUsers = topUsers
        };

        var message = await _messageFormatter.FormatTournamentAsync(step.Message, tournamentData, cancellationToken);

        var buttons = await _scenarioRepository.GetButtonsByStepIdAsync(step.Id, cancellationToken);

        var isNewMessage = inputData == "start" || inputData == "new_message";

        return new CommandResult
        {
            Message = message,
            Emoji = inputData == "refresh" ? "🏆" : string.Empty,
            Keyboard = [.. buttons],
            IsFinal = step.IsFinal,
            IsNewMessage = isNewMessage
        };
    }

    private async Task<List<LeaderboardEntryDto>> GetTopUsersAsync(int top, CancellationToken cancellationToken)
    {
        var topStats = await _statsRepository.GetTopStatsByUserIdAsync(top, cancellationToken);

        if (topStats.Count == 0)
        {
            return [];
        }

        var entries = topStats
            .Select((stat, index) => new LeaderboardEntryDto
            {
                Rank = index + 1,
                ExternalUserId = stat.ExternalUserId,
                DisplayName = stat.UserName,
                RankName = stat.RankPoints.ToString("N0", CultureInfo.InvariantCulture) + " RP",
                RankPoints = stat.RankPoints
            })
            .ToList();

        return entries;
    }
}
