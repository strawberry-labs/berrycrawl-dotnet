namespace Berrycrawl;

public partial interface IAccountClient
{
    WithRawResponseTask<AccountResponse> GetAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
