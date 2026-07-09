using ByteWatch.Api.Interfaces;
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
}