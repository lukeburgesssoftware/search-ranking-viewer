namespace SearchScraper;

using System.Text.RegularExpressions;

public static class UrlExtractor
{
    /// <summary>
    /// Pulls out all URLs with the given className from the html.
    /// </summary>
    public static List<string> ExtractUrls(string className, string html)
    {
        var urls = new List<string>();

        // Regex to match <a class="className" ... href="...">
        var regex = new Regex($@"<a[^>]*class=""{Regex.Escape(className)}""[^>]*href=""([^""]+)""", RegexOptions.IgnoreCase);
        var matches = regex.Matches(html);

        foreach (Match match in matches)
            if (match.Groups.Count > 1)
                urls.Add(match.Groups[1].Value); // Groups[1] is the URL itself

        return urls;
    }

    /// <summary>
    /// Gets a list of 1-based positions of the targetUrl in the list,
    /// or returns a list of just 0 if the url is invalid or not found.
    /// </summary>
    public static List<int> GetUrlRank(List<string> urls, string targetUrl)
    {
        try
        {
            var indices = new List<int>();

            // Add "https://" if missing
            if (!targetUrl.StartsWith("http://") && !targetUrl.StartsWith("https://"))
                targetUrl = "https://" + targetUrl;

            var targetUri = new Uri(targetUrl);
            for (int i = 0; i < urls.Count; i++)
            {
                var uri = new Uri(urls[i]);
                if (uri.Host.Equals(targetUri.Host, StringComparison.OrdinalIgnoreCase))
                    indices.Add(i + 1); // +1 to move to 1-based indexing
            }

            if (indices.Count > 0)
                return indices;
            else
                return [0]; // return just 0 if not found
        }
        catch
        {
            return [0]; // return just 0 if invalid url
        }
    }
}