namespace RateLimiter.Core.Models;

public class RateLimitOptions
{
    public int AllowedRequests { get; set; }
    public int WindowInSeconds { get; set; }
}
