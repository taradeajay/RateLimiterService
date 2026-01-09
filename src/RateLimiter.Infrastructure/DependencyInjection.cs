using Microsoft.Extensions.DependencyInjection;
using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Services;

namespace RateLimiter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IRequestLogStore, InMemoryRequestLogStore>();
        services.AddSingleton<IRateLimiter, SlidingWindowRateLimiter>();
        return services;
    }
}
