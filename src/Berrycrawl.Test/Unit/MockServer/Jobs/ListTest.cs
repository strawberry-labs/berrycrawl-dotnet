using global::Berrycrawl;
using global::Berrycrawl.Test.Unit.MockServer;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer.Jobs;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "data": {
                "jobs": [
                  {
                    "completed": 1,
                    "completedAt": "2024-01-15T09:30:00.000Z",
                    "createdAt": "2024-01-15T09:30:00.000Z",
                    "creditsUsed": 1,
                    "error": "error",
                    "failed": 1,
                    "id": "id",
                    "startedAt": "2024-01-15T09:30:00.000Z",
                    "status": "status",
                    "total": 1,
                    "type": "crawl"
                  },
                  {
                    "completed": 1,
                    "completedAt": "2024-01-15T09:30:00.000Z",
                    "createdAt": "2024-01-15T09:30:00.000Z",
                    "creditsUsed": 1,
                    "error": "error",
                    "failed": 1,
                    "id": "id",
                    "startedAt": "2024-01-15T09:30:00.000Z",
                    "status": "status",
                    "total": 1,
                    "type": "crawl"
                  }
                ],
                "pagination": {
                  "limit": 1,
                  "page": 1,
                  "total": 1,
                  "totalPages": 1
                }
              },
              "success": true
            }
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/jobs").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Jobs.ListAsync(new ListJobsRequest());
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "data": {
                "jobs": [
                  {
                    "createdAt": "2024-01-15T09:30:00.000Z",
                    "creditsUsed": 1,
                    "id": "id",
                    "status": "status",
                    "total": 1,
                    "type": "crawl"
                  }
                ],
                "pagination": {
                  "limit": 1,
                  "page": 1,
                  "total": 1,
                  "totalPages": 1
                }
              },
              "success": true
            }
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/jobs").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Jobs.ListAsync(new ListJobsRequest());
        JsonAssert.AreEqual(response, mockResponse);
    }
}
