using global::Berrycrawl;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ScreenshotTest : BaseMockServerTest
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
                    .WithPath("/screenshot")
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

        var response = await Client.ScreenshotAsync(
            new ScreenshotDto
            {
                BlockAds = null,
                ClickSelector = null,
                Clip = null,
                ColorScheme = null,
                Cookies = null,
                Delay = null,
                Device = null,
                DisableAnimations = null,
                Format = null,
                FullPage = null,
                FullPageAlgorithm = null,
                Headers = null,
                HideFixedElements = null,
                HideSelectors = null,
                Location = null,
                MaskColor = null,
                MaskSelectors = null,
                MaxHeight = null,
                OmitBackground = null,
                Proxy = null,
                Quality = null,
                ReducedMotion = null,
                RemoveChatWidgets = null,
                RemoveCookieBanners = null,
                RemoveOverlays = null,
                ResponseFormat = null,
                Scale = null,
                ScrollDelay = null,
                ScrollPage = null,
                Selector = null,
                Styles = null,
                Timeout = null,
                Url = "url",
                Viewport = null,
                WaitForSelector = null,
                WaitUntil = null,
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
                    .WithPath("/screenshot")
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

        var response = await Client.ScreenshotAsync(
            new ScreenshotDto { Url = "https://example.com" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
