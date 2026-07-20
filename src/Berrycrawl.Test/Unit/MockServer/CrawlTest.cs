using global::Berrycrawl;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CrawlTest : BaseMockServerTest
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
              "id": "id",
              "invalidURLs": [
                "invalidURLs",
                "invalidURLs"
              ],
              "success": true,
              "url": "url"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/crawl")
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

        var response = await Client.CrawlAsync(
            new CrawlDto
            {
                AllowExternalLinks = null,
                AllowSubdomains = null,
                CrawlEntireDomain = null,
                DeduplicateSimilarUrLs = null,
                Delay = null,
                ExcludePaths = null,
                IgnoreQueryParameters = null,
                IncludePaths = null,
                Limit = null,
                MaxConcurrency = null,
                MaxDiscoveryDepth = null,
                Prompt = null,
                ScrapeOptions = null,
                Sitemap = null,
                Url = "url",
                Webhook = null,
                ZeroDataRetention = null,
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
              "id": "id",
              "invalidURLs": [
                "invalidURLs"
              ],
              "success": true,
              "url": "url"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/crawl")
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

        var response = await Client.CrawlAsync(new CrawlDto { Url = "https://example.com" });
        JsonAssert.AreEqual(response, mockResponse);
    }
}
