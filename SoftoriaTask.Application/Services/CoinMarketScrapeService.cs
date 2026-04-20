using HtmlAgilityPack;
using SoftoriaTask.Application.DTOs;
using SoftoriaTask.Application.Services.Contracts;
using System.Globalization;

namespace SoftoriaTask.Application.Services
{
    public class CoinMarketScrapeService : IScraperService
    {
        private readonly HttpClient _client;

        public CoinMarketScrapeService(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
            _client.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/124.0.0.0 Safari/537.36");
            _client.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
        }

        public async Task<List<TokenDTO>> ScrapePage()
        {
            var html = await _client.GetStringAsync("https://coinmarketcap.com/all/views/all/");

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var rows = doc.DocumentNode.SelectNodes("//table//tbody/tr");

            if (rows == null) return new();

            var tokens = new List<TokenDTO>();
            foreach (var row in rows)
            {
                var cells = row.SelectNodes("td");
                if (cells == null || cells.Count < 8) continue;

                try
                {
                    tokens.Add(new TokenDTO
                    {
                        Name = cells[1].SelectSingleNode(".//a[contains(@class, 'cmc-table__column-name--name')]")?.InnerText.Trim() ?? string.Empty,
                        Symbol = cells[2].InnerText.Trim(),
                        Price = ParseDecimal(cells[4].InnerText),
                        MarketCap = ParseDecimal(cells[3].SelectSingleNode(".//span[@data-nosnippet='true']")?.InnerText ?? "0"),
                        Volume24h = ParseDecimal(cells[6].InnerText),
                        ChangePercent1h = ParseDecimal(cells[7].SelectSingleNode(".//div")?.InnerText.Trim() ?? "0"),
                    });
                }
                catch { }
            }

            return tokens;
        }

        private decimal ParseDecimal(string value)
        {
            value = value.
                Replace("$", "").
                Replace(",", "").
                Replace("%", "").
                Trim();

            return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) ? result : 0;
        }
    }
}