using ByteWatch.Api.Interfaces.Media.ExternalMedia;
using ByteWatch.Api.Services.ExternalMedia;
using ByteWatch.Api.Services.ExternalMedia.Providers;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ByteWatch.Api.Controllers;

[ApiController]
[Route("api/externalmedia")]
public class ExternalMediaController : ControllerBase
{
    [HttpGet("search")]
    [ProducesResponseType(typeof(List<ExternalMediaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] string title, [FromQuery] MediaType type)
    {
        var providers = new List<IExternalMediaProvider>
        {
            new TestExternalMediaProvider()
        };

        var manager = new ExternalMediaManager(providers);

        var result = await manager.SearchAsync(title, type);

        return Ok(result);
    }
}