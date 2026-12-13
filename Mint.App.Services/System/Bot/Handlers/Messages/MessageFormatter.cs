using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Mint.App.Services.System.Bot.Handlers.Commands.Dto;
using Mint.App.Services.UserInteractive.Duels.Dto;
using Mint.App.Services.UserInteractive.Profiles.Dto;
using Mint.App.Services.UserInteractive.Referral.Dto;
using Mint.Common.Contracts.UserInteractive.Duels;
using Mint.Database.Entities.UserInteractive.UserCategories.Dto;

namespace Mint.App.Services.System.Bot.Handlers.Messages;

/// <inheritdoc cref="IMessageFormatter"/>
public sealed class MessageFormatter(TimeProvider timeProvider) : IMessageFormatter
{
    private readonly TimeProvider _timeProvider = timeProvider
        ?? throw new ArgumentNullException(nameof(timeProvider));

    /// <inheritdoc />
    public async Task<string> FormatProfileAsync(string messageTemplate, UserProfileDto userProfileDto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userProfileDto);

        var replacements = new Dictionary<string, string>
        {
            ["{{user_id}}"] = userProfileDto.ExternalUserId.ToString(CultureInfo.InvariantCulture),
            ["{{username}}"] = userProfileDto.UserName ?? "Не указан",
            ["{{first_name}}"] = userProfileDto.FirstName ?? "",
            ["{{last_name}}"] = userProfileDto.LastName ?? "",
            ["{{balance}}"] = userProfileDto.Balance.ToString("N0", CultureInfo.InvariantCulture) ?? "0",
            ["{{total_duels}}"] = userProfileDto.TotalDuels.ToString(CultureInfo.InvariantCulture) ?? "0",
            ["{{wins}}"] = userProfileDto.TotalWins.ToString(CultureInfo.InvariantCulture) ?? "0",
            ["{{losses}}"] = userProfileDto.TotalLosses.ToString(CultureInfo.InvariantCulture) ?? "0",
            ["{{draws}}"] = userProfileDto.TotalDraws.ToString(CultureInfo.InvariantCulture) ?? "0",
            ["{{winrate}}"] = userProfileDto.Winrate.ToString(CultureInfo.InvariantCulture),
            ["{{rank_name}}"] = userProfileDto.RankName ?? "Новичок",
            ["{{rank_emoji}}"] = userProfileDto.RankEmoji ?? "🌱",
            ["{{rank_points}}"] = userProfileDto.RankPoints.ToString("N0", CultureInfo.InvariantCulture) ?? "",
            ["{{referral_count}}"] = userProfileDto.ReferralCount.ToString(CultureInfo.InvariantCulture) ?? "0",
            ["{{total_referral_bonus}}"] = userProfileDto.TotalReferralBonus.ToString("N0", CultureInfo.InvariantCulture) ?? "0",
            ["{{streak_days}}"] = userProfileDto.StreakDays.ToString("N0", CultureInfo.InvariantCulture) ?? "0",
            ["{{total_daily_bonus}}"] = userProfileDto.TotalDailyBonus.ToString("N0", CultureInfo.InvariantCulture) ?? "0",
            ["{{member_since}}"] = userProfileDto.CreatedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
        };

        if (_timeProvider.GetUtcNow() >= userProfileDto.NextDailyAvailableAt)
        {
            replacements["{{bonus_status}}"] = "Доступен 🎁";
        }
        else
        {
            var timeLeft = userProfileDto.NextDailyAvailableAt - _timeProvider.GetUtcNow();
            replacements["{{bonus_status}}"] = $"Через {timeLeft:hh\\:mm\\:ss}";
        }

        var resultMessage = replacements.Aggregate(messageTemplate, (current, kvp) => current.Replace(kvp.Key, kvp.Value, StringComparison.InvariantCultureIgnoreCase));

        return await Task.FromResult(resultMessage);
    }

    /// <inheritdoc />
    public async Task<string> FormatLeaderboardAsync(string messageTemplate, LeaderboardResultDto leaderboardResult, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(leaderboardResult);

        var replacements = new Dictionary<string, string>
        {
            ["{{leaderboard_entries}}"] = BuildLeaderboardEntries(leaderboardResult.Entries),
            ["{{user_rank_info}}"] = BuildUserRankInfo(leaderboardResult.UserRank, leaderboardResult.UserEntry),
            ["{{total_users}}"] = leaderboardResult.TotalUsers.ToString(CultureInfo.InvariantCulture)
        };

        return await Task.FromResult(replacements.Aggregate(
            messageTemplate,
            (current, kvp) => current.Replace(kvp.Key, kvp.Value, StringComparison.InvariantCultureIgnoreCase)));
    }

    private static string BuildLeaderboardEntries(IReadOnlyCollection<LeaderboardEntryDto> entries)
    {
        if (entries == null || entries.Count == 0)
        {
            return "Пока нет участников. Станьте первым! 🚀";
        }

        var sb = new StringBuilder();

        foreach (var entry in entries)
        {
            var escDisplayName = MarkdownV2Escaper.Escape(entry.DisplayName);
            var escRankName = MarkdownV2Escaper.Escape(entry.RankName);

            var medal = entry.Rank switch
            {
                1 => "🥇",
                2 => "🥈",
                3 => "🥉",
                _ => "🎖"
            };

            sb.AppendLine(CultureInfo.CurrentCulture, $"{medal} **{entry.Rank}.** {escDisplayName} — {escRankName} • {entry.RankPoints:N0} RP");
        }

        return sb.ToString();
    }

    private static string BuildUserRankInfo(int? userRank, LeaderboardEntryDto? userEntry)
    {
        if (!userRank.HasValue || userEntry == null)
        {
            return "👤 **Вы ещё не участвовали в дуэлях**";
        }

        return $"👤 **Ваше место в рейтинге:** #{userRank.Value} ({userEntry.RankPoints:N0} RP)";
    }

        /// <inheritdoc />
    public Task<string> FormatDuelAsync(string messageTemplate, DuelCardDto duelCard, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(duelCard);

        var replacements = new Dictionary<string, string>
        {
            ["{{duel_id}}"] = duelCard.DuelId.ToString(CultureInfo.InvariantCulture),
            ["{{category_name}}"] = duelCard.CategoryName,
            ["{{question}}"] = duelCard.Question,
            ["{{description}}"] = duelCard.Description,
            ["{{time_left}}"] = duelCard.TimeLeft
        };

        var formattedMessage = replacements.Aggregate(messageTemplate, (current, kvp) => current.Replace(kvp.Key, kvp.Value, StringComparison.InvariantCultureIgnoreCase));

        return Task.FromResult(formattedMessage);
    }

    /// <inheritdoc />
    public Task<string> FormatBetAsync(string messageTemplate, BetDataDto betData, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(betData);

        var replacements = new Dictionary<string, string>
        {
            ["{{selected_option}}"] = betData.SelectedOption,
            ["{{balance}}"] = betData.Balance.ToString("N0", CultureInfo.InvariantCulture)
        };

        var formattedMessage = replacements.Aggregate(messageTemplate, (current, kvp) => current.Replace(kvp.Key, kvp.Value, StringComparison.InvariantCultureIgnoreCase));

        return Task.FromResult(formattedMessage);
    }

    /// <inheritdoc />
    public Task<string> FormatSuccessAsync(string messageTemplate, SuccessDataDto successData, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(successData);

        var replacements = new Dictionary<string, string>
        {
            ["{{selected_option}}"] = successData.SelectedOption,
            ["{{bet_amount}}"] = successData.BetAmount.ToString("N0", CultureInfo.InvariantCulture),
            ["{{time_left}}"] = successData.TimeLeft
        };

        var formattedMessage = replacements.Aggregate(messageTemplate, (current, kvp) => current.Replace(kvp.Key, kvp.Value, StringComparison.InvariantCultureIgnoreCase));

        return Task.FromResult(formattedMessage);
    }

    /// <inheritdoc />
    public Task<string> FormatCategoriesAsync(string messageTemplate, Collection<CategoryDto> categories, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(messageTemplate);

        var categoriesList = categories
            .Select(c => $"• {c.Name}")
            .Aggregate((a, b) => $"{a}\n{b}");

        return Task.FromResult(messageTemplate.Replace("{{categories_list}}", categoriesList, StringComparison.InvariantCultureIgnoreCase));
    }

    /// <inheritdoc />
    public async Task<string> FormatReferralMessageAsync(
        string messageTemplate,
        ReferralDataDto referralData,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(referralData);

        var replacements = new Dictionary<string, string>
        {
            ["{{referral_code}}"] = referralData.ReferralCode,
            ["{{referral_count}}"] = referralData.ReferralCount.ToString(CultureInfo.InvariantCulture),
            ["{{referral_amount}}"] = referralData.ReferralAmount.ToString("N0", CultureInfo.InvariantCulture),
            ["{{bot_username}}"] =  referralData.BotUserName
        };

        var formattedMessage = replacements.Aggregate(
            messageTemplate,
            (current, kvp) => current.Replace(kvp.Key, kvp.Value, StringComparison.InvariantCultureIgnoreCase));

        return await Task.FromResult(formattedMessage);
    }

    /// <inheritdoc />
    public async Task<string> FormatDuelHistoryAsync(
        string messageTemplate,
        IReadOnlyList<DuelHistoryDto> history,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(history);

        var entries = BuildDuelHistoryEntries(history);
        var duelDate = history.Count > 0 ? history[0].VotedAt.Date : DateTime.UtcNow.Date;

        var wins = history.Count(h => h.Result == DuelVoteResultType.Win);
        var losses = history.Count(h => h.Result == DuelVoteResultType.Loss);
        var draws = history.Count(h => h.Result == DuelVoteResultType.Draw);

        var totalBets = history.Sum(h => h.BetAmount);
        var totalIncome = history.Sum(h => h.PayoutAmount);
        var rpChange = history.Where(h => h.Result == DuelVoteResultType.Win).Sum(h => h.PayoutAmount);
        var netTotal = totalIncome - totalBets;

        var replacements = new Dictionary<string, string>
        {
            ["{{duel_history_entries}}"] = entries,
            ["{{duel_history_date}}"] = $"Последнее закрытие: {duelDate:dd.MM.yyyy}",
            ["{{total_duels}}"] = history.Count.ToString(CultureInfo.InvariantCulture),
            ["{{wins}}"] = wins.ToString(CultureInfo.InvariantCulture),
            ["{{losses}}"] = losses.ToString(CultureInfo.InvariantCulture),
            ["{{draws}}"] = draws.ToString(CultureInfo.InvariantCulture),
            ["{{rp_change}}"] = FormatRpChange(rpChange),
            ["{{total_bets}}"] = totalBets.ToString(CultureInfo.InvariantCulture),
            ["{{total_income}}"] = totalIncome.ToString(CultureInfo.InvariantCulture),
            ["{{net_total}}"] = FormatNetTotal(netTotal)
        };

        var formattedMessage = replacements.Aggregate(
            messageTemplate,
            (current, kvp) => current.Replace(kvp.Key, kvp.Value, StringComparison.InvariantCultureIgnoreCase));

        return await Task.FromResult(formattedMessage);
    }

    private static string BuildDuelHistoryEntries(IReadOnlyList<DuelHistoryDto> history)
    {
        if (history == null || history.Count == 0)
        {
            return "💼 <i>Итог дня пуст. Сыграйте свою первую дуэль!</i>";
        }

        var sb = new StringBuilder();

        foreach (var duel in history)
        {
            var resultEmoji = duel.Result switch
            {
                DuelVoteResultType.Win => "✅",
                DuelVoteResultType.Loss => "❌",
                DuelVoteResultType.Draw => "🤝",
                _ => "⏳"
            };

            sb.AppendLine(CultureInfo.CurrentCulture, $"{resultEmoji} **#{duel.DuelId}** | {duel.CategoryName}");
            sb.AppendLine(CultureInfo.CurrentCulture, $"   💰 Ставка: {duel.BetAmount:N0} 🪙 | Выплата: {duel.PayoutAmount:N0} 🪙");
            sb.AppendLine(CultureInfo.CurrentCulture, $"   📅 {duel.VotedAt:dd.MM.yyyy HH:mm}");
        }

        return sb.ToString();
    }

    private static string FormatRpChange(decimal rpChange)
    {
        var sign = rpChange >= 0 ? "+" : "";
        return $"{sign}{rpChange:N0} 🪙";
    }

    private static string FormatNetTotal(decimal netTotal)
    {
        var sign = netTotal >= 0 ? "+" : "";
        return $"{sign}{netTotal:N0} 🪙";
    }

    /// <inheritdoc />
    public Task<string> FormatTournamentAsync(
        string messageTemplate,
        TournamentCommandDto tournamentData,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tournamentData);

        var replacements = new Dictionary<string, string>
        {
            ["{{tournament_name}}"] = tournamentData.TournamentName,
            ["{{tournament_description}}"] = tournamentData.TournamentDescription,
            ["{{winning_points}}"] = tournamentData.WinningPoints.ToString("N0", CultureInfo.InvariantCulture),
            ["{{winner_places}}"] = tournamentData.WinnerPlaces.ToString(CultureInfo.InvariantCulture),
            ["{{end_date}}"] = tournamentData.EndDateText,
            ["{{user_points}}"] = tournamentData.UserPoints.ToString("N0", CultureInfo.InvariantCulture),
            ["{{progress_percent}}"] = tournamentData.ProgressPercent.ToString(CultureInfo.InvariantCulture),
            ["{{time_left}}"] = tournamentData.TimeLeftText,
            ["{{tournament_top}}"] = BuildTournamentTop(tournamentData.TopUsers)
        };

        var formattedMessage = replacements.Aggregate(
            messageTemplate,
            (current, kvp) => current.Replace(kvp.Key, kvp.Value, StringComparison.InvariantCultureIgnoreCase));

        return Task.FromResult(formattedMessage);
    }

    private static string BuildTournamentTop(IReadOnlyCollection<LeaderboardEntryDto> entries)
    {
        if (entries == null || entries.Count == 0)
        {
            return "Пока нет участников. Станьте первым! 🚀";
        }

        var sb = new StringBuilder();

        foreach (var entry in entries)
        {
            var escDisplayName = MarkdownV2Escaper.Escape(entry.DisplayName);
            var escRankName = MarkdownV2Escaper.Escape(entry.RankName);

            var medal = entry.Rank switch
            {
                1 => "🥇",
                2 => "🥈",
                3 => "🥉",
                _ => "🎖"
            };

            sb.AppendLine(CultureInfo.CurrentCulture, $"{medal} **{entry.Rank}.** {escDisplayName} — {escRankName}");
        }

        return sb.ToString();
    }
}
