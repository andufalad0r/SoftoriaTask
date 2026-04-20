using SoftoriaTask.Application.DTOs;

namespace SoftoriaTask.Application.Services.Contracts
{
    public interface IScraperService
    {
        Task<List<TokenDTO>> ScrapePage();
    }
}
