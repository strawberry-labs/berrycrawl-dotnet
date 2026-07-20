using global::Berrycrawl;
using global::Berrycrawl.Test.Unit.MockServer;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer.Jobs;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "data": {
                "errors": [
                  {
                    "error": "error",
                    "url": "url"
                  },
                  {
                    "error": "error",
                    "url": "url"
                  }
                ],
                "result": {
                  "key": "value"
                },
                "resultPagination": {
                  "limit": 1,
                  "page": 1,
                  "total": 1,
                  "totalPages": 1
                },
                "results": [
                  {
                    "results": {
                      "key": "value"
                    }
                  },
                  {
                    "results": {
                      "key": "value"
                    }
                  }
                ],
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
              "success": true
            }
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/jobs/id").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Jobs.GetAsync(new GetJobsRequest { Id = "id" });
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "data": {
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
                "type": "crawl",
                "errors": [
                  {}
                ],
                "result": {
                  "key": "value"
                },
                "resultPagination": {
                  "limit": 1,
                  "page": 1,
                  "total": 1,
                  "totalPages": 1
                },
                "results": [
                  {
                    "key": "value"
                  }
                ]
              },
              "success": true
            }
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/jobs/id").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Jobs.GetAsync(new GetJobsRequest { Id = "id" });
        JsonAssert.AreEqual(response, mockResponse);
    }
}
