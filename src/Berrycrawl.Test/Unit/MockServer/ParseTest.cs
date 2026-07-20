using global::Berrycrawl;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ParseTest : BaseMockServerTest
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
                    .WithPath("/parse")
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

        var response = await Client.ParseAsync(new ParseDto { Timeout = null, Url = "url" });
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "url": "https://example.com/report.pdf"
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
                    .WithPath("/parse")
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

        var response = await Client.ParseAsync(
            new ParseDto { Url = "https://example.com/report.pdf" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
