namespace Berrycrawl;

public partial interface IBrandClient
{
    /// <summary>
    /// Send one website URL. BerryCrawl returns the brand identity found on that site.
    /// </summary>
    WithRawResponseTask<BrandResponse> RetrieveAsync(
        BrandDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
