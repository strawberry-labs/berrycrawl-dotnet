using global::System.Net.Http;

namespace Berrycrawl.Core;

internal static class HttpMethodExtensions
{
    public static readonly HttpMethod Patch = new("PATCH");
}
