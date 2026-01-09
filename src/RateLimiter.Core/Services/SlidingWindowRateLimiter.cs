
using Microsoft.Extensions.Options;
//using RateLimiter.Api.Config;
using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;

namespace RateLimiter.Core.Services;

public class SlidingWindowRateLimiter : IRateLimiter
{
    private readonly IRequestLogStore _store;
    private readonly IOptionsMonitor<RateLimitOptions> _options;

    public SlidingWindowRateLimiter(IRequestLogStore store, IOptionsMonitor<RateLimitOptions> options)
    {
        _store = store;
        _options = options;
    }

    public RateLimitResult IsAllowed(string userId)
    {
        var settings = _options.CurrentValue;
        var window = TimeSpan.FromSeconds(settings.WindowInSeconds);

        var timestamps = _store.GetRequestLog(userId);

        var now = DateTime.UtcNow;

        timestamps.RemoveAll(t => t < now - window);

        if (timestamps.Count >= settings.AllowedRequests)
        {
            return new RateLimitResult
            {
                Allowed = false,
                Message = "Too Many Requests"
            };
        }

        _store.SaveRequest(userId, now);

        return new RateLimitResult
        {
            Allowed = true,
            Message = "OK"
        };
    }
}
