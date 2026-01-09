using RateLimiter.Core.Services;
using RateLimiter.Core.Models;
using RateLimiter.Infrastructure;
using Microsoft.Extensions.Options;
using Xunit;
using System;

public class SlidingWindowRateLimiterTests
{
    private SlidingWindowRateLimiter CreateLimiter(int limit, int windowSeconds)
    {
        var options = Options.Create(new RateLimitOptions
        {
            AllowedRequests = limit,
            WindowInSeconds = windowSeconds
        });

        return new SlidingWindowRateLimiter(new InMemoryRequestLogStore(), new OptionsMonitorStub(options));
    }

    [Fact]
    public void Allows_First_Request()
    {
        var limiter = CreateLimiter(2, 60);
        var result = limiter.IsAllowed("user1");

        Assert.True(result.Allowed);
    }
}

public class OptionsMonitorStub : IOptionsMonitor<RateLimitOptions>
{
    private RateLimitOptions _value;
    public OptionsMonitorStub(IOptions<RateLimitOptions> options)
    {
        _value = options.Value;
    }
    public RateLimitOptions CurrentValue => _value;
    public RateLimitOptions Get(string name) => _value;
    public IDisposable OnChange(Action<RateLimitOptions, string> listener) => null!;
}
