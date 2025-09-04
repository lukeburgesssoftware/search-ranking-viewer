using SearchScraper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IScraper>(provider => new Scraper("www.google.co.uk"));
builder.Services.AddCors(options => // Add CORS policy
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();

app.MapGet("/pageranks", async (IScraper _scraper, string query, string url) =>
{
    var results = await _scraper.GetHtmlAsync(query);
    var googleClassName = "zReHs"; // TODO: find this class name dynamically from the HTML
    var urls = UrlExtractor.ExtractUrls(googleClassName, results);
    var rank = UrlExtractor.GetUrlRank(urls, url);
    var rankString = string.Join(", ", rank); // format the response

    return rankString;
})
.WithName("GetPageRanks")
.WithOpenApi();

app.Run();
