namespace Berrycrawl;

public partial interface IJobsClient
{
    WithRawResponseTask<ListJobsResponse> ListAsync(
        ListJobsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<JobResponse> GetAsync(
        GetJobsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CancelJobResponse> CancelAsync(
        CancelJobsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
