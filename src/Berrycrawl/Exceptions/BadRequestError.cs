namespace Berrycrawl;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class BadRequestError(object body, global::Berrycrawl.RawResponse? rawResponse = null)
    : BerrycrawlApiException("BadRequestError", 400, body, rawResponse: rawResponse);
