using global::Berrycrawl.Test.Unit.MockServer;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer.Account;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "data": {
                "createdAt": "2024-01-15T09:30:00.000Z",
                "credits": 1,
                "email": "email",
                "id": "id",
                "lifetimeSpendUsd": 1.1,
                "plan": {
                  "concurrency": 1,
                  "id": "id",
                  "name": "name",
                  "queueLimit": 1,
                  "rateLimitPerMinute": 1
                },
                "queue": {
                  "active": 1,
                  "waiting": 1
                }
              },
              "success": true
            }
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/account").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Account.GetAsync();
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "data": {
                "createdAt": "2024-01-15T09:30:00.000Z",
                "credits": 1,
                "email": "email",
                "id": "id",
                "lifetimeSpendUsd": 1.1,
                "plan": {
                  "concurrency": 1,
                  "id": "id",
                  "name": "name",
                  "queueLimit": 1,
                  "rateLimitPerMinute": 1
                },
                "queue": {
                  "active": 1,
                  "waiting": 1
                }
              },
              "success": true
            }
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/account").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Account.GetAsync();
        JsonAssert.AreEqual(response, mockResponse);
    }
}
