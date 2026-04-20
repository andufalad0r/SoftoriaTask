using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SoftoriaTask.Application.Services.Contracts;
using SoftoriaTask.Domain;

namespace SoftoriaTask.Infrastructure.BackgroundServices
{
    public class CoinMarketScraperBackgroundService : BackgroundService
    {
        private readonly ILogger<CoinMarketScraperBackgroundService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly TimeSpan _interval = TimeSpan.FromSeconds(5);

        public CoinMarketScraperBackgroundService(
            ILogger<CoinMarketScraperBackgroundService> logger,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("CoinMarket Scraper Background Service started.");

            using var timer = new PeriodicTimer(_interval);

            while (!stoppingToken.IsCancellationRequested &&
                   await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    _logger.LogInformation("Scraping CoinMarketCap at: {time}", DateTimeOffset.Now);

                    await ScrapeAndPersistAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while scraping CoinMarketCap.");
                }
            }

            _logger.LogInformation("CoinMarket Scraper Background Service stopped.");
        }

        private async Task ScrapeAndPersistAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var scraperService = scope.ServiceProvider.GetRequiredService<IScraperService>();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var tokens = await scraperService.ScrapePage();

            if (tokens == null || !tokens.Any())
            {
                _logger.LogWarning("Scraping returned no data.");
                return;
            }

            // Delete existing data
            await dbContext.Tokens.ExecuteDeleteAsync(cancellationToken);
            _logger.LogInformation("Cleared existing tokens from DB.");

            // Map DTOs to entities and insert
            var entities = tokens.Select(t => new Token
            {
                Name = t.Name ?? "",
                Symbol = t.Symbol ?? "",
                Price = t.Price,
                MarketCap = t.MarketCap,
                Volume24h = t.Volume24h,
                ChangePercent1h = t.ChangePercent1h,
            }).ToList();

            await dbContext.Tokens.AddRangeAsync(entities, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Saved {count} tokens to DB.", entities.Count);
        }
    }
}