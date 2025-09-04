namespace SearchScraperTests;

using SearchScraper;

public class UrlExtractorTests
{
    [Test]
    public void ExtractUrlsShouldExtractUrlCorrectly()
    {
        var actual = UrlExtractor.ExtractUrls("zReHs",
        """
            <div>
                <a class="zReHs" href="www.infotrack.co.uk">
            </div>
            <div>
                <a class="zReHs" href="www.gov.uk">
            </div>
            <div>
                <a class="abc" href="www.example.com">
            </div>
        """);

        var expected = new List<string> { "www.infotrack.co.uk", "www.gov.uk" };

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void UrlRankShouldReturnRanksOfUrl()
    {
        var targetUrl = "www.infotrack.co.uk";
        var targetUri = "https://" + targetUrl;
        var urls = new List<string> { "https://www.gov.uk", targetUri, "https://www.bbc.co.uk", targetUri };

        var actual = UrlExtractor.GetUrlRank(urls, targetUrl);

        var expected = new List<int> { 2, 4 };

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void UrlRankShouldReturnZeroIfUrlNotFound()
    {
        var targetUri = "https://www.infotrack.co.uk";
        var urls = new List<string> { "https://www.gov.uk", targetUri, "https://www.bbc.co.uk", targetUri };

        var actual = UrlExtractor.GetUrlRank(urls, "https://www.google.com");

        var expected = new List<int> { 0 };

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void UrlRankShouldReturnZeroIfInvalidUrl()
    {
        var targetUri = "https://www.infotrack.co.uk";
        var urls = new List<string> { "https://www.gov.uk", targetUri, "https://www.bbc.co.uk", targetUri };

        var actual = UrlExtractor.GetUrlRank(urls, "infotrack");

        var expected = new List<int> { 0 };

        Assert.That(actual, Is.EqualTo(expected));
    }
}