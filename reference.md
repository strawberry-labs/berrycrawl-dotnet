# Reference
<details><summary><code>client.<a href="/src/Berrycrawl/Berrycrawl.cs">CrawlAsync</a>(CrawlDto { ... }) -> WithRawResponseTask&lt;JobCreatedResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CrawlAsync(new CrawlDto { Url = "https://example.com" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CrawlDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.<a href="/src/Berrycrawl/Berrycrawl.cs">ExtractAsync</a>(ExtractDto { ... }) -> WithRawResponseTask&lt;JobCreatedResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ExtractAsync(
    new ExtractDto
    {
        Prompt = "Extract all product names, prices, and descriptions from these pages",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ExtractDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.<a href="/src/Berrycrawl/Berrycrawl.cs">MapAsync</a>(MapDto { ... }) -> WithRawResponseTask&lt;MapResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MapAsync(new MapDto { Url = "https://example.com" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MapDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.<a href="/src/Berrycrawl/Berrycrawl.cs">ParseAsync</a>(ParseDto { ... }) -> WithRawResponseTask&lt;ScrapeResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ParseAsync(new ParseDto { Url = "https://example.com/report.pdf" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ParseDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.<a href="/src/Berrycrawl/Berrycrawl.cs">ScrapeAsync</a>(ScrapeDto { ... }) -> WithRawResponseTask&lt;ScrapeResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ScrapeAsync(new ScrapeDto());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ScrapeDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.<a href="/src/Berrycrawl/Berrycrawl.cs">ScreenshotAsync</a>(ScreenshotDto { ... }) -> WithRawResponseTask&lt;ScrapeResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cookie banners, blocking overlays, chat widgets, and lazy loading are handled by default. Every cleanup pass can be controlled per request.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ScreenshotAsync(new ScreenshotDto { Url = "https://example.com" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ScreenshotDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.<a href="/src/Berrycrawl/Berrycrawl.cs">SearchAsync</a>(SearchDto { ... }) -> WithRawResponseTask&lt;SearchResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SearchAsync(new SearchDto { Query = "machine learning tutorials" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Account
<details><summary><code>client.Account.<a href="/src/Berrycrawl/Account/AccountClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;AccountResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Account.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Brand
<details><summary><code>client.Brand.<a href="/src/Berrycrawl/Brand/BrandClient.cs">RetrieveAsync</a>(BrandDto { ... }) -> WithRawResponseTask&lt;BrandResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Send one website URL. BerryCrawl returns the brand identity found on that site.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Brand.RetrieveAsync(new BrandDto { Url = "https://stripe.com" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `BrandDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Jobs
<details><summary><code>client.Jobs.<a href="/src/Berrycrawl/Jobs/JobsClient.cs">ListAsync</a>(ListJobsRequest { ... }) -> WithRawResponseTask&lt;ListJobsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Jobs.ListAsync(new ListJobsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListJobsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Jobs.<a href="/src/Berrycrawl/Jobs/JobsClient.cs">GetAsync</a>(GetJobsRequest { ... }) -> WithRawResponseTask&lt;JobResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Jobs.GetAsync(new GetJobsRequest { Id = "id" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetJobsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Jobs.<a href="/src/Berrycrawl/Jobs/JobsClient.cs">CancelAsync</a>(CancelJobsRequest { ... }) -> WithRawResponseTask&lt;CancelJobResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Jobs.CancelAsync(new CancelJobsRequest { Id = "id" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CancelJobsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Webhooks
<details><summary><code>client.Webhooks.<a href="/src/Berrycrawl/Webhooks/WebhooksClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;ListWebhooksResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/Berrycrawl/Webhooks/WebhooksClient.cs">CreateAsync</a>(CreateWebhookDto { ... }) -> WithRawResponseTask&lt;WebhookResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.CreateAsync(
    new CreateWebhookDto
    {
        Events = new List<string>() { "crawl.completed", "extract.failed" },
        Url = "https://api.example.com/webhooks",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateWebhookDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/Berrycrawl/Webhooks/WebhooksClient.cs">GetAsync</a>(GetWebhooksRequest { ... }) -> WithRawResponseTask&lt;WebhookResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.GetAsync(new GetWebhooksRequest { Id = "id" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetWebhooksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/Berrycrawl/Webhooks/WebhooksClient.cs">DeleteAsync</a>(DeleteWebhooksRequest { ... }) -> WithRawResponseTask&lt;MessageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.DeleteAsync(new DeleteWebhooksRequest { Id = "id" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteWebhooksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/Berrycrawl/Webhooks/WebhooksClient.cs">UpdateAsync</a>(UpdateWebhookDto { ... }) -> WithRawResponseTask&lt;WebhookResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.UpdateAsync(new UpdateWebhookDto { Id = "id" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateWebhookDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/Berrycrawl/Webhooks/WebhooksClient.cs">TestAsync</a>(TestWebhookDto { ... }) -> WithRawResponseTask&lt;TestWebhookResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.TestAsync(new TestWebhookDto { Id = "id", Event = "crawl.completed" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `TestWebhookDto` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

