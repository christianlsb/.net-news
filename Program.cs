using Microsoft.Playwright;

class Program
{
    static async Task Main(string[] args)
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(new()
        {
            Headless = true,
        });
        var page = await browser.NewPageAsync();

        await page.GotoAsync("https://g1.globo.com/", new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = 60000
        });

        await page.WaitForSelectorAsync(".feed-post-body", new PageWaitForSelectorOptions
        {
            Timeout = 30000
        });

        for (int i = 0; i < 5; i++)
        {
            await page.EvaluateAsync("window.scrollBy(0, window.innerHeight)");
            await page.WaitForTimeoutAsync(1000);
        }

        var posts = new List<Post>();
        var postsHTMLElements = page.Locator(".feed-post-body");

        for (var index = 0; index < await postsHTMLElements.CountAsync(); index++)
        {
            var postHTMLElement = postsHTMLElements.Nth(index);

            string? name = null;
            string? category = null;
            string? url = null;

            var nameLocator = postHTMLElement.Locator("h2 p");
            if (await nameLocator.CountAsync() > 0)
            {
                name = (await nameLocator.First.TextContentAsync())?.Trim();
            }

            var categoryLocator = postHTMLElement.Locator(".feed-post-metadata-section");
            if (await categoryLocator.CountAsync() > 0)
            {
                category = (await categoryLocator.First.TextContentAsync())?.Trim();
            }

            var urlLocator = postHTMLElement.Locator(".feed-post-link");
            if (await urlLocator.CountAsync() > 0)
            {
                url = await urlLocator.First.GetAttributeAsync("href");
            }

            if (!string.IsNullOrEmpty(name))
            {
                var post = new Post { Name = name, Url = url, Category = category };
                posts.Add(post);
            }
        }
    }
}

class Post
{
    public string? Name { get; set; }
    public string? Url { get; set; }
    public string? Category { get; set; }
}