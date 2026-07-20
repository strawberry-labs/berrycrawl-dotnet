namespace Berrycrawl;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class NotFoundError(object body, global::Berrycrawl.RawResponse? rawResponse = null)
    : BerrycrawlApiException("NotFoundError", 404, body, rawResponse: rawResponse);
