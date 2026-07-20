using global::Berrycrawl;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ExtractTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "prompt": "prompt"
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
                    .WithPath("/extract")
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

        var response = await Client.ExtractAsync(
            new ExtractDto
            {
                Agent = null,
                EnableWebSearch = null,
                IgnoreInvalidUrLs = null,
                IgnoreSitemap = null,
                IncludeSubdomains = null,
                Prompt = "prompt",
                Schema = null,
                ScrapeOptions = null,
                ShowSources = null,
                Urls = null,
                Webhook = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "prompt": "Extract all product names, prices, and descriptions from these pages"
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
                    .WithPath("/extract")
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

        var response = await Client.ExtractAsync(
            new ExtractDto
            {
                Prompt = "Extract all product names, prices, and descriptions from these pages",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
