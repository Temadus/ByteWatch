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
    private readonly IExternalManager _externalManager;

    public ExternalMediaController(IExternalManager externalManager)
    {
        _externalManager = externalManager;
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<ExternalMediaPreviewDto>>> Search(string title, MediaType type)
    {
        return Ok(await _externalManager.SearchAsync(title, type));
    }

    [HttpGet("details")]
    public async Task<ActionResult<ExternalMediaDto>> Details([FromQuery] ExternalProvider providerName, [FromQuery] string externalId, [FromQuery] MediaType type)
    {
        var media = await _externalManager.GetDetailsAsync(providerName, externalId, type);

        if (media == null)
            return NotFound();

        return Ok(media);
    }
}