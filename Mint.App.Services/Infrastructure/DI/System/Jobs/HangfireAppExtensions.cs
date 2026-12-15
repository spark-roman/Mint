using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Mint.App.Services.System.DuelsGeneration.Jobs;
using Mint.App.Services.System.News.Jobs;
using Mint.App.Services.System.Tournaments.Jobs;
using Mint.App.Services.System.WinCalculation.Jobs;

namespace Mint.App.Services.Infrastructure.DI.System.Jobs;

/// <summary>
/// Hangfire service extensions
/// </summary>
public static class HangfireAppExtensions
{
    /// <summary>
    /// Schedule recurring jobs
    /// </summary>
    /// <param name="serviceProvider"></param>
    public static void ScheduleRecurringJobs(this IServiceProvider serviceProvider)
    {
        var jobManager = serviceProvider.GetRequiredService<IRecurringJobManager>();

        jobManager.AddOrUpdate(
            "duel-jobs",
            () => serviceProvider.GetRequiredService<DuelPayoutPipelineJob>().ExecuteAsync(),
            "0 4 * * *",
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });

        jobManager.AddOrUpdate(
            "tournament-completion-job",
            () => serviceProvider.GetRequiredService<TournamentCompletionJob>().ExecuteAsync(),
            "30 4 * * *",
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });

        jobManager.AddOrUpdate(
            "news-collection-job",
            () => serviceProvider.GetRequiredService<NewsCollectionJob>().ExecuteAsync(),
            "0 5 * * *",
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });

        jobManager.AddOrUpdate(
            "duel-generation-job",
            () => serviceProvider.GetRequiredService<DuelGenerationJob>().ExecuteAsync(),
            "30 5 * * *",
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });

        jobManager.RemoveIfExists("duel-payout-job");
        jobManager.RemoveIfExists("payout-execution-job");
        jobManager.RemoveIfExists("duel-publish-job");
    }
}
