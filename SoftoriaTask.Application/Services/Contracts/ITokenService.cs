using SoftoriaTask.Application.DTOs;

namespace SoftoriaTask.Application.Services.Contracts
{
    public interface ITokenService
    {
        public Task<List<TokenDTO>> GetTokens();
    }
}
