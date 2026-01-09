using RateLimiter.Core.Models;

namespace RateLimiter.Core.Interfaces;

public interface IRateLimiter
{
    RateLimitResult IsAllowed(string userId);
}
