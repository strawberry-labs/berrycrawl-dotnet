using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record ScreenshotDto
{
    /// <summary>
    /// Block common advertising and analytics requests
    /// </summary>
    [JsonPropertyName("blockAds")]
    public bool? BlockAds { get; set; }

    /// <summary>
    /// Click this CSS selector before capture
    /// </summary>
    [JsonPropertyName("clickSelector")]
    public string? ClickSelector { get; set; }

    /// <summary>
    /// Capture an exact pixel rectangle instead of the page
    /// </summary>
    [JsonPropertyName("clip")]
    public ScreenshotClipDto? Clip { get; set; }

    [JsonPropertyName("colorScheme")]
    public ScreenshotDtoColorScheme? ColorScheme { get; set; }

    /// <summary>
    /// Cookies to set before loading the page
    /// </summary>
    [JsonPropertyName("cookies")]
    public IEnumerable<ScreenshotCookieDto>? Cookies { get; set; }

    /// <summary>
    /// Extra settling time after the page is ready, in milliseconds
    /// </summary>
    [JsonPropertyName("delay")]
    public double? Delay { get; set; }

    /// <summary>
    /// Named viewport preset
    /// </summary>
    [JsonPropertyName("device")]
    public ScreenshotDtoDevice? Device { get; set; }

    [JsonPropertyName("disableAnimations")]
    public bool? DisableAnimations { get; set; }

    [JsonPropertyName("format")]
    public ScreenshotDtoFormat? Format { get; set; }

    /// <summary>
    /// Capture the complete page instead of only the viewport
    /// </summary>
    [JsonPropertyName("fullPage")]
    public bool? FullPage { get; set; }

    /// <summary>
    /// auto uses native capture for normal pages and stitched slices for very tall pages
    /// </summary>
    [JsonPropertyName("fullPageAlgorithm")]
    public ScreenshotDtoFullPageAlgorithm? FullPageAlgorithm { get; set; }

    /// <summary>
    /// Headers sent while loading the page
    /// </summary>
    [JsonPropertyName("headers")]
    public Dictionary<string, object?>? Headers { get; set; }

    /// <summary>
    /// Show fixed/sticky UI once instead of repeating it in stitched captures
    /// </summary>
    [JsonPropertyName("hideFixedElements")]
    public bool? HideFixedElements { get; set; }

    /// <summary>
    /// Hide matching elements before capture
    /// </summary>
    [JsonPropertyName("hideSelectors")]
    public IEnumerable<string>? HideSelectors { get; set; }

    [JsonPropertyName("location")]
    public ScreenshotLocationDto? Location { get; set; }

    [JsonPropertyName("maskColor")]
    public string? MaskColor { get; set; }

    /// <summary>
    /// Cover matching elements with a solid privacy mask
    /// </summary>
    [JsonPropertyName("maskSelectors")]
    public IEnumerable<string>? MaskSelectors { get; set; }

    /// <summary>
    /// Maximum full-page height. Prevents endless captures on infinite pages.
    /// </summary>
    [JsonPropertyName("maxHeight")]
    public double? MaxHeight { get; set; }

    /// <summary>
    /// Use a transparent background where the page allows it
    /// </summary>
    [JsonPropertyName("omitBackground")]
    public bool? OmitBackground { get; set; }

    /// <summary>
    /// Proxy mode
    /// </summary>
    [JsonPropertyName("proxy")]
    public ScreenshotDtoProxy? Proxy { get; set; }

    /// <summary>
    /// JPEG or WebP quality
    /// </summary>
    [JsonPropertyName("quality")]
    public double? Quality { get; set; }

    [JsonPropertyName("reducedMotion")]
    public bool? ReducedMotion { get; set; }

    /// <summary>
    /// Hide common support and chat widgets
    /// </summary>
    [JsonPropertyName("removeChatWidgets")]
    public bool? RemoveChatWidgets { get; set; }

    /// <summary>
    /// Accept known consent dialogs, hide remaining cookie banners, and restore page scrolling
    /// </summary>
    [JsonPropertyName("removeCookieBanners")]
    public bool? RemoveCookieBanners { get; set; }

    /// <summary>
    /// Remove newsletter gates, modal backdrops, and blocking overlays
    /// </summary>
    [JsonPropertyName("removeOverlays")]
    public bool? RemoveOverlays { get; set; }

    /// <summary>
    /// Return a CDN URL or an inline data URL
    /// </summary>
    [JsonPropertyName("responseFormat")]
    public ScreenshotDtoResponseFormat? ResponseFormat { get; set; }

    /// <summary>
    /// Capture at CSS pixel size or the emulated device pixel ratio
    /// </summary>
    [JsonPropertyName("scale")]
    public ScreenshotDtoScale? Scale { get; set; }

    /// <summary>
    /// Pause between lazy-load scroll steps, in milliseconds
    /// </summary>
    [JsonPropertyName("scrollDelay")]
    public double? ScrollDelay { get; set; }

    /// <summary>
    /// Scroll through the page first so lazy content is loaded
    /// </summary>
    [JsonPropertyName("scrollPage")]
    public bool? ScrollPage { get; set; }

    /// <summary>
    /// Capture one element instead of the page
    /// </summary>
    [JsonPropertyName("selector")]
    public string? Selector { get; set; }

    /// <summary>
    /// CSS rules to apply before capture
    /// </summary>
    [JsonPropertyName("styles")]
    public IEnumerable<string>? Styles { get; set; }

    [JsonPropertyName("timeout")]
    public double? Timeout { get; set; }

    /// <summary>
    /// Public webpage URL to capture
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <summary>
    /// Custom viewport. Overrides the named device dimensions.
    /// </summary>
    [JsonPropertyName("viewport")]
    public ScreenshotViewportDto? Viewport { get; set; }

    /// <summary>
    /// Wait for this CSS selector before capture
    /// </summary>
    [JsonPropertyName("waitForSelector")]
    public string? WaitForSelector { get; set; }

    /// <summary>
    /// Page readiness milestone used before capture
    /// </summary>
    [JsonPropertyName("waitUntil")]
    public ScreenshotDtoWaitUntil? WaitUntil { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
