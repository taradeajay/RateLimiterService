using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
//using RateLimiter.Api.Config;
using RateLimiter.Core.Models;
using RateLimiter.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RateLimitOptions>(builder.Configuration.GetSection("RateLimit"));
builder.Services.AddInfrastructure();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();
