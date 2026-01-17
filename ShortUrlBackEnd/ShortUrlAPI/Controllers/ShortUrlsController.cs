using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShortUrl.API.Extensions;
using ShortUrl.Application.DTOs.ShortUrls;
using ShortUrl.Application.Interfaces;

namespace ShortUrl.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShortUrlsController : ControllerBase
    {
        private readonly IShortUrlService _service;

        public ShortUrlsController(IShortUrlService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateShortUrlDto dto)
        {
            var result = await _service.CreateAsync(
                dto,
                User.GetUserId(),
                User.IsAdmin());

            return Ok(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(
                id,
                User.GetUserId(),
                User.IsAdmin());

            return NoContent();
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> Redirect(string code)
        {
            var url = await _service.ResolveAsync(code);
            return base.Redirect(url);
        }
    }
}
