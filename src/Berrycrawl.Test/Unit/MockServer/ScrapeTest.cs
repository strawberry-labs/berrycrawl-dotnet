using global::Berrycrawl;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ScrapeTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {}
            """;

        const string mockResponse = """
            {
              "credits": {
                "used": 1
              },
              "data": {
                "data": {
                  "key": "value"
                }
              },
              "error": "error",
              "metadata": {
                "contentType": "contentType",
                "statusCode": 1,
                "timestamp": "2024-01-15T09:30:00.000Z",
                "title": "title",
                "url": "url"
              },
              "success": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/scrape")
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

        var response = await Client.ScrapeAsync(
            new ScrapeDto
            {
                Actions = null,
                BlockAds = null,
                Domain = null,
                ExcludeTags = null,
                ExtractionSchema = null,
                Formats = null,
                Headers = null,
                IncludeTags = null,
                Location = null,
                MaxAge = null,
                Mobile = null,
                OnlyMainContent = null,
                Proxy = null,
                RemoveBase64Images = null,
                ScreenshotAsBase64 = null,
                SkipTlsVerification = null,
                StoreInCache = null,
                Timeout = null,
                Url = null,
                WaitFor = null,
                ZeroDataRetention = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {}
            """;

        const string mockResponse = """
            {
              "credits": {
                "used": 1
              },
              "data": {
                "key": "value"
              },
              "error": "error",
              "metadata": {
                "contentType": "contentType",
                "statusCode": 1,
                "timestamp": "2024-01-15T09:30:00.000Z",
                "title": "title",
                "url": "url"
              },
              "success": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/scrape")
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

        var response = await Client.ScrapeAsync(new ScrapeDto());
        JsonAssert.AreEqual(response, mockResponse);
    }
}
