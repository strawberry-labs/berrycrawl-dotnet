using global::Berrycrawl;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class MapTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "url": "url"
            }
            """;

        const string mockResponse = """
            {
              "creditsUsed": 1,
              "links": [
                {
                  "description": "description",
                  "title": "title",
                  "url": "url"
                },
                {
                  "description": "description",
                  "title": "title",
                  "url": "url"
                }
              ],
              "success": true,
              "total": 1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/map")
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

        var response = await Client.MapAsync(
            new MapDto
            {
                IgnoreQueryParameters = null,
                IncludeSubdomains = null,
                Limit = null,
                Location = null,
                Search = null,
                Sitemap = null,
                Timeout = null,
                Url = "url",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "url": "https://example.com"
            }
            """;

        const string mockResponse = """
            {
              "creditsUsed": 1,
              "links": [
                {
                  "description": "description",
                  "title": "title",
                  "url": "url"
                }
              ],
              "success": true,
              "total": 1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/map")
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

        var response = await Client.MapAsync(new MapDto { Url = "https://example.com" });
        JsonAssert.AreEqual(response, mockResponse);
    }
}
