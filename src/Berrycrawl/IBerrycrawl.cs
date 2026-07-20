namespace Berrycrawl;

public partial interface IBerrycrawl
{
    public IAccountClient Account { get; }
    public IBrandClient Brand { get; }
    public IJobsClient Jobs { get; }
    public IWebhooksClient Webhooks { get; }
    WithRawResponseTask<JobCreatedResponse> CrawlAsync(
        CrawlDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<JobCreatedResponse> ExtractAsync(
        ExtractDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<MapResponse> MapAsync(
        MapDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ScrapeResponse> ParseAsync(
        ParseDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ScrapeResponse> ScrapeAsync(
        ScrapeDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Cookie banners, blocking overlays, chat widgets, and lazy loading are handled by default. Every cleanup pass can be controlled per request.
    /// </summary>
    WithRawResponseTask<ScrapeResponse> ScreenshotAsync(
        ScreenshotDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<SearchResponse> SearchAsync(
        SearchDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
