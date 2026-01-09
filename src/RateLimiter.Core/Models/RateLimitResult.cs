namespace RateLimiter.Core.Models;

public class RateLimitResult
{
    public bool Allowed { get; set; }
    public string Message { get; set; } = "";
}
