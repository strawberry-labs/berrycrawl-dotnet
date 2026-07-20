using global::Berrycrawl;
using global::Berrycrawl.Test.Unit.MockServer;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer.Webhooks;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "events": [
                "events",
                "events"
              ],
              "url": "url"
            }
            """;

        const string mockResponse = """
            {
              "data": {
                "createdAt": "2024-01-15T09:30:00.000Z",
                "events": [
                  "events",
                  "events"
                ],
                "id": "id",
                "isActive": true,
                "recentDeliveries": [
                  {
                    "recentDeliveries": {
                      "key": "value"
                    }
                  },
                  {
                    "recentDeliveries": {
                      "key": "value"
                    }
                  }
                ],
                "secret": "secret",
                "updatedAt": "2024-01-15T09:30:00.000Z",
                "url": "url"
              },
              "success": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/webhooks")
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

        var response = await Client.Webhooks.CreateAsync(
            new CreateWebhookDto
            {
                Events = new List<string>() { "events", "events" },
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
              "events": [
                "crawl.completed",
                "extract.failed"
              ],
              "url": "https://api.example.com/webhooks"
            }
            """;

        const string mockResponse = """
            {
              "data": {
                "createdAt": "2024-01-15T09:30:00.000Z",
                "events": [
                  "events"
                ],
                "id": "id",
                "isActive": true,
                "recentDeliveries": [
                  {
                    "key": "value"
                  }
                ],
                "secret": "secret",
                "updatedAt": "2024-01-15T09:30:00.000Z",
                "url": "url"
              },
              "success": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/webhooks")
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

        var response = await Client.Webhooks.CreateAsync(
            new CreateWebhookDto
            {
                Events = new List<string>() { "crawl.completed", "extract.failed" },
                Url = "https://api.example.com/webhooks",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
