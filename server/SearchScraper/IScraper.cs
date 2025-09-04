namespace SearchScraper;

public interface IScraper
{
    /// <summary>
    /// Used to get the HTML from a webpage with the given query string
    /// </summary>
    public Task<string> GetHtmlAsync(string query);
}
