namespace Berrycrawl;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class UnauthorizedError(object body, global::Berrycrawl.RawResponse? rawResponse = null)
    : BerrycrawlApiException("UnauthorizedError", 401, body, rawResponse: rawResponse);
