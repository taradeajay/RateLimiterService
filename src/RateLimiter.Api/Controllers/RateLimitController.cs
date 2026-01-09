using Microsoft.AspNetCore.Mvc;
using RateLimiter.Core.Interfaces;

namespace RateLimiter.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class RateLimitController : ControllerBase
{
    private readonly IRateLimiter _rateLimiter;

    public RateLimitController(IRateLimiter rateLimiter)
    {
        _rateLimiter = rateLimiter;
    }

    [HttpPost("check")]
    public IActionResult Check([FromBody] CheckRequest request)
    {
        var result = _rateLimiter.IsAllowed(request.UserId);

        if (result.Allowed)
            return Ok(result);

        return StatusCode(429, result);
    }
}

public class CheckRequest
{
    public string UserId { get; set; } = "";
}
