using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoftoriaTask.Application.Services.Contracts;

namespace SoftoriaTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokensController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public TokensController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpGet("scrape")]
        public async Task<IActionResult> Scrape()
        {
            var result = await _tokenService.GetTokens();

            return Ok(result);
        }
    }
}
