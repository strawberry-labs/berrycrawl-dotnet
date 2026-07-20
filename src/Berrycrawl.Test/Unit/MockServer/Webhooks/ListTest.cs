using global::Berrycrawl.Test.Unit.MockServer;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer.Webhooks;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "data": [
                {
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
                {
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
                }
              ],
              "success": true
            }
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/webhooks").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Webhooks.ListAsync();
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "data": [
                {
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
                }
              ],
              "success": true
            }
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/webhooks").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Webhooks.ListAsync();
        JsonAssert.AreEqual(response, mockResponse);
    }
}
