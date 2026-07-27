using ByteWatch.Api.Interfaces.Media;
using ByteWatch.Shared.DTOs.Media;
using Microsoft.AspNetCore.Mvc;

namespace ByteWatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaController : ControllerBase
{
    private readonly IMediaService _mediaService;
    
    public MediaController(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var media = await _mediaService.GetAllAsync();

        return Ok(media);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var media = await _mediaService.GetByIdAsync(id);

        if (media == null)
            return NotFound();

        return Ok(media);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMediaDto media)
    {
        var created = await _mediaService.CreateAsync(media);

        return Ok(created);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, MediaDto media)
    {
        var updated = await _mediaService.UpdateAsync(id, media);

        if (!updated)
            return NotFound();

        return Ok();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _mediaService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return Ok();
    }
}