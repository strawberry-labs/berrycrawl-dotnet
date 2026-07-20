namespace Berrycrawl;

public partial interface IWebhooksClient
{
    WithRawResponseTask<ListWebhooksResponse> ListAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<WebhookResponse> CreateAsync(
        CreateWebhookDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<WebhookResponse> GetAsync(
        GetWebhooksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<MessageResponse> DeleteAsync(
        DeleteWebhooksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<WebhookResponse> UpdateAsync(
        UpdateWebhookDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<TestWebhookResponse> TestAsync(
        TestWebhookDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
