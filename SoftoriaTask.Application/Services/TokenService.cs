using Microsoft.EntityFrameworkCore;
using SoftoriaTask.Application.DTOs;
using SoftoriaTask.Application.Services.Contracts;
using SoftoriaTask.Infrastructure;

namespace SoftoriaTask.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly AppDbContext _dbContext;

        public TokenService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<TokenDTO>> GetTokens()
        {
            return await _dbContext.Tokens
                .Select(t => new TokenDTO
                {
                    Name = t.Name,
                    Symbol = t.Symbol,
                    Price = t.Price,
                    MarketCap = t.MarketCap,
                    Volume24h = t.Volume24h,
                    ChangePercent1h = t.ChangePercent1h,
                })
                .ToListAsync();
        }
    }
}