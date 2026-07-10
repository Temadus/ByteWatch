using ByteWatch.Api.Interfaces;
using ByteWatch.Shared.DTOs;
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
    public IActionResult GetAll()
    {
        return Ok(_mediaService.GetAll());
    }
    [HttpGet("{id}")]
    public IActionResult GetById(string id)
    {
        var media = _mediaService.GetById(id);

        if (media == null)
            return NotFound();

        return Ok(media);
    }

    [HttpPost]
    public IActionResult Create(MediaDto media)
    {
        var created = _mediaService.Create(media);

        return Ok(created);
    }
    [HttpPut("{id}")]
    public IActionResult Update(string id, MediaDto media)
    {
        var updated = _mediaService.Update(id, media);

        if (!updated)
            return NotFound();

        return Ok();
    }
    [HttpPut("{id}/{property}")]
    public IActionResult UpdateProperty(string id, string property, [FromBody] string value)
    {
        var updated = _mediaService.UpdateProperty(id, property, value);

        if (!updated)
            return NotFound();
        
        return Ok();
    }
    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        var deleted = _mediaService.Delete(id);

        if (!deleted)
            return NotFound();

        return Ok();
    }
}