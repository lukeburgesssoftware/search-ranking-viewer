namespace SearchScraper;

using OpenQA.Selenium.Chrome;

public class Scraper(string baseUrl) : IScraper
{
    /// <summary>
    /// Uses Selenium to automate Chrome to get the HTML from the given url with given search query
    /// </summary>
    public async Task<string> GetHtmlAsync(string query)
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--disable-blink-features=AutomationControlled");
        options.AddArgument("--user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/139.0.0.0 Safari/537.3");
        options.AddExcludedArgument("enable-automation");

        using var driver = new ChromeDriver(options);
        driver.Navigate().GoToUrl($"https://{baseUrl}/search?num=100&q={Uri.EscapeDataString(query)}&ie=utf-8&oe=utf-8");
        await Task.Delay(2000); // Wait for page to load

        var html = driver.PageSource;
        driver.Quit();
        return html;
    }
}
