using global::Berrycrawl;
using global::Berrycrawl.Test.Unit.MockServer;
using global::Berrycrawl.Test.Utils;
using NUnit.Framework;

namespace Berrycrawl.Test.Unit.MockServer.Brand;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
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
              "data": {
                "brand": {
                  "branding": {
                    "colors": {
                      "accent": "accent",
                      "background": "background",
                      "link": "link",
                      "primary": "primary",
                      "secondary": "secondary",
                      "textPrimary": "textPrimary"
                    },
                    "colorScheme": "light",
                    "components": {
                      "buttonPrimary": {
                        "background": "background",
                        "borderColor": "borderColor",
                        "borderRadius": "borderRadius",
                        "shadow": "shadow",
                        "textColor": "textColor"
                      },
                      "buttonSecondary": {
                        "background": "background",
                        "borderColor": "borderColor",
                        "borderRadius": "borderRadius",
                        "shadow": "shadow",
                        "textColor": "textColor"
                      },
                      "input": {
                        "background": "background",
                        "borderColor": "borderColor",
                        "borderRadius": "borderRadius",
                        "shadow": "shadow",
                        "textColor": "textColor"
                      }
                    },
                    "images": {
                      "favicon": "favicon",
                      "logo": "logo",
                      "ogImage": "ogImage"
                    },
                    "spacing": {
                      "baseUnit": 1.1,
                      "borderRadius": "borderRadius"
                    },
                    "typography": {
                      "fontFamilies": {
                        "heading": "heading",
                        "primary": "primary"
                      },
                      "fontSizes": {
                        "body": "body",
                        "h1": "h1",
                        "h2": "h2"
                      },
                      "fontStacks": {
                        "body": [
                          "body",
                          "body"
                        ],
                        "heading": [
                          "heading",
                          "heading"
                        ],
                        "paragraph": [
                          "paragraph",
                          "paragraph"
                        ]
                      }
                    }
                  },
                  "colors": [
                    {
                      "hex": "hex",
                      "name": "name"
                    },
                    {
                      "hex": "hex",
                      "name": "name"
                    }
                  ],
                  "description": "description",
                  "domain": "domain",
                  "fonts": [
                    {
                      "family": "family",
                      "weights": [
                        "weights",
                        "weights"
                      ]
                    },
                    {
                      "family": "family",
                      "weights": [
                        "weights",
                        "weights"
                      ]
                    }
                  ],
                  "images": [
                    {
                      "height": 1,
                      "theme": "theme",
                      "type": "type",
                      "url": "url",
                      "width": 1
                    },
                    {
                      "height": 1,
                      "theme": "theme",
                      "type": "type",
                      "url": "url",
                      "width": 1
                    }
                  ],
                  "language": "language",
                  "logos": [
                    {
                      "height": 1,
                      "theme": "theme",
                      "type": "type",
                      "url": "url",
                      "width": 1
                    },
                    {
                      "height": 1,
                      "theme": "theme",
                      "type": "type",
                      "url": "url",
                      "width": 1
                    }
                  ],
                  "name": "name",
                  "socials": [
                    {
                      "network": "network",
                      "url": "url"
                    },
                    {
                      "network": "network",
                      "url": "url"
                    }
                  ],
                  "tagline": "tagline"
                },
                "meta": {
                  "cached": true,
                  "creditsUsed": 1,
                  "fetchedAt": "2024-01-15T09:30:00.000Z",
                  "sourceUrl": "sourceUrl"
                }
              },
              "success": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/brand")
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

        var response = await Client.Brand.RetrieveAsync(
            new BrandDto
            {
                Refresh = null,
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
              "url": "https://stripe.com"
            }
            """;

        const string mockResponse = """
            {
              "data": {
                "brand": {
                  "branding": {
                    "colors": {},
                    "colorScheme": "light",
                    "components": {},
                    "images": {},
                    "spacing": {
                      "baseUnit": 1.1
                    },
                    "typography": {
                      "fontFamilies": {},
                      "fontSizes": {},
                      "fontStacks": {
                        "body": [
                          "body"
                        ],
                        "heading": [
                          "heading"
                        ],
                        "paragraph": [
                          "paragraph"
                        ]
                      }
                    }
                  },
                  "colors": [
                    {
                      "hex": "hex"
                    }
                  ],
                  "description": "description",
                  "domain": "domain",
                  "fonts": [
                    {
                      "family": "family"
                    }
                  ],
                  "images": [
                    {
                      "type": "type",
                      "url": "url"
                    }
                  ],
                  "language": "language",
                  "logos": [
                    {
                      "type": "type",
                      "url": "url"
                    }
                  ],
                  "name": "name",
                  "socials": [
                    {
                      "network": "network",
                      "url": "url"
                    }
                  ],
                  "tagline": "tagline"
                },
                "meta": {
                  "cached": true,
                  "creditsUsed": 1,
                  "fetchedAt": "2024-01-15T09:30:00.000Z",
                  "sourceUrl": "sourceUrl"
                }
              },
              "success": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/brand")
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

        var response = await Client.Brand.RetrieveAsync(
            new BrandDto { Url = "https://stripe.com" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
