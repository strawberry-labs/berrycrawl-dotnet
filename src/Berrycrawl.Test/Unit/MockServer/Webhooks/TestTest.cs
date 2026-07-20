using global::Berrycrawl;
using global::Berrycrawl.Test.Unit.MockServer;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer.Webhooks;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class TestTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "event": "event"
            }
            """;

        const string mockResponse = """
            {
              "event": "event",
              "message": "message",
              "payload": {
                "payload": {
                  "key": "value"
                }
              },
              "success": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/webhooks/id/test")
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

        var response = await Client.Webhooks.TestAsync(
            new TestWebhookDto
            {
                Id = "id",
                Event = "event",
                Payload = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "event": "crawl.completed"
            }
            """;

        const string mockResponse = """
            {
              "event": "event",
              "message": "message",
              "payload": {
                "key": "value"
              },
              "success": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/webhooks/id/test")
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

        var response = await Client.Webhooks.TestAsync(
            new TestWebhookDto { Id = "id", Event = "crawl.completed" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
