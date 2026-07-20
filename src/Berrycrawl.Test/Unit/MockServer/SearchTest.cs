using global::Berrycrawl;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class SearchTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "query": "query"
            }
            """;

        const string mockResponse = """
            {
              "creditsUsed": 1,
              "data": [
                {
                  "provider": "parallel",
                  "publishedDate": "publishedDate",
                  "snippet": "snippet",
                  "source": "source",
                  "title": "title",
                  "url": "url"
                },
                {
                  "provider": "parallel",
                  "publishedDate": "publishedDate",
                  "snippet": "snippet",
                  "source": "source",
                  "title": "title",
                  "url": "url"
                }
              ],
              "provider": "parallel",
              "query": "query",
              "success": true,
              "total": 1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/search")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.SearchAsync(
            new SearchDto
            {
                Categories = null,
                Country = null,
                Limit = null,
                Location = null,
                Query = "query",
                Sources = null,
                Tbs = null,
                Timeout = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "query": "machine learning tutorials"
            }
            """;

        const string mockResponse = """
            {
              "creditsUsed": 1,
              "data": [
                {
                  "provider": "parallel",
                  "publishedDate": "publishedDate",
                  "snippet": "snippet",
                  "source": "source",
                  "title": "title",
                  "url": "url"
                }
              ],
              "provider": "parallel",
              "query": "query",
              "success": true,
              "total": 1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/search")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.SearchAsync(
            new SearchDto { Query = "machine learning tutorials" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
