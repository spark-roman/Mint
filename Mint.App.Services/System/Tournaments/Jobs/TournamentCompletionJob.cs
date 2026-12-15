using Microsoft.Extensions.Logging;
using Mint.App.Services.Infrastructure.Jobs;
using Mint.App.Services.System.Tournaments.Handlers;

namespace Mint.App.Services.System.Tournaments.Jobs;

/// <inheritdoc cref="ITournamentCompletionJob"/>
public sealed class TournamentCompletionJob(
    ITournamentCompletionHandler completionHandler,
    ILogger<TournamentCompletionJob> logger)
    : HangfireJobBase(logger), ITournamentCompletionJob
{
    private readonly ITournamentCompletionHandler _completionHandler = completionHandler
        ?? throw new ArgumentNullException(nameof(completionHandler));

    /// <inheritdoc />
    public Task ExecuteAsync() =>
        ExecuteAsync(
            TimeSpan.FromMinutes(5),
            async ct =>
            {
                var completed = await _completionHandler.ProcessAsync(ct);
                return completed ? 1 : 0;
            },
            "TournamentCompletionJob");
}
