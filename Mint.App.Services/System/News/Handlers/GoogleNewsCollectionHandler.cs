using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Mint.App.Services.System.News.Dto;
using Mint.App.Services.System.News.Google;
using Mint.Database.Entities.News.Dto;
using Mint.Database.Entities.News.Repositories;
using Mint.Database.Entities.UserInteractive.UserCategories.Dto;
using Mint.Database.Entities.UserInteractive.UserCategories.Repositories;

namespace Mint.App.Services.System.News.Handlers;

/// <summary>
/// Handler for collecting news from Google/GNews API
/// </summary>
public sealed class GoogleNewsCollectionHandler(
    IGoogleNewsClient googleNewsClient,
    ICategoryRepository categoryRepository,
    INewsRepository newsRepository,
    IOptions<GNewsSettings> settings,
    TimeProvider timeProvider,
    ILogger<GoogleNewsCollectionHandler> logger) : IGoogleNewsCollectionHandler
{
    private readonly IGoogleNewsClient _googleNewsClient = googleNewsClient ?? throw new ArgumentNullException(nameof(googleNewsClient));
    private readonly ICategoryRepository _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
    private readonly INewsRepository _newsRepository = newsRepository ?? throw new ArgumentNullException(nameof(newsRepository));
    private readonly GNewsSettings _settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
    private readonly TimeProvider _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    private readonly ILogger<GoogleNewsCollectionHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    /// <inheritdoc/>
    public async Task<NewsCollectionResult> CollectAsync(CancellationToken cancellationToken)
    {
        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Starting news collection using GNews (DaysBack: {DaysBack})", _settings.DaysBack);
        }

        var result = new NewsCollectionResult
        {
            TotalFetched = 0,
            NewSaved = 0,
            SkippedDuplicates = 0,
            FailedSources = 0,
            Errors = []
        };

        var cutoffDate = _timeProvider.GetUtcNow().AddDays(-_settings.DaysBack);
        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug("Using cutoff date: {CutoffDate}", cutoffDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        var existingLinks = await _newsRepository.GetLinksSinceAsync(cutoffDate, cancellationToken);
        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug("Loaded {LinkCount} existing links since {CutoffDate}", existingLinks.Count, cutoffDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        var categories = await _categoryRepository.GetAllActiveForAIAsync(cancellationToken);
        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("Found {Count} active categories for GNews collection", categories.Count);
        }

        var allNewItems = new List<NewsCreateDto>();
        var seenLinks = new HashSet<string>();

        foreach (var category in categories)
        {
            try
            {
                var query = GenerateSearchQuery(category);
                if (_logger.IsEnabled(LogLevel.Debug))
                {
                    _logger.LogDebug("Searching news for category '{CategoryCode}' with query: {Query}", category.Code, query);
                }

                var newsItems = await _googleNewsClient.SearchAsync(query, category.Code, cancellationToken);
                result.TotalFetched += newsItems.Count;

                var totalItems = newsItems.Count;
                var newItems = newsItems
                    .Select(item => (Normalized: NewsLinkNormalizer.Normalize(item.Link), item))
                    .Where(x => !existingLinks.Contains(x.Normalized))
                    .Select(x => new NewsCreateDto
                    {
                        Title = x.item.Title,
                        Link = x.Normalized,
                        Description = x.item.Description,
                        Content = x.item.Content,
                        PublishedAt = x.item.PublishedAt,
                        CategoryCode = x.item.CategoryCode
                    })
                    .ToList();

                result.SkippedDuplicates += totalItems - newItems.Count;

                foreach (var item in newItems)
                {
                    if (seenLinks.Add(item.Link))
                        allNewItems.Add(item);
                }
            }
            catch (InvalidOperationException ex)
            {
                result.FailedSources++;
                result.Errors.Add($"Category '{category.Code}': {ex.Message}");
                if (_logger.IsEnabled(LogLevel.Error))
                {
                    _logger.LogError(ex, "Failed to collect news for category '{CategoryCode}'", category.Code);
                }
            }
        }

        if (allNewItems.Count > 0)
        {
            await _newsRepository.CreateManyAsync(new Collection<NewsCreateDto>(allNewItems), cancellationToken);
            result.NewSaved = allNewItems.Count;
        }

        if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation(
                "GNews collection completed. Total: {Total}, New: {New}, Duplicates: {Duplicates}, Failed: {Failed}",
                result.TotalFetched,
                result.NewSaved,
                result.SkippedDuplicates,
                result.FailedSources);
        }

        return result;
    }

    /// <summary>
    /// Generates a search query from category SearchKeywords.
    /// </summary>
    private static string GenerateSearchQuery(CategoryDto category)
    {
        if (string.IsNullOrWhiteSpace(category.SearchKeywords))
            throw new InvalidOperationException($"No search keywords found for category '{category.Code}'");

        return string.Join(" ", category.SearchKeywords.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }
}
