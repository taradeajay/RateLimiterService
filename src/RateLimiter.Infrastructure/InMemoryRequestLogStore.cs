using RateLimiter.Core.Interfaces;
using System;
using System.Collections.Generic;

namespace RateLimiter.Infrastructure;

public class InMemoryRequestLogStore : IRequestLogStore
{
    private readonly Dictionary<string, List<DateTime>> _storage = new();

    public List<DateTime> GetRequestLog(string userId)
    {
        if (!_storage.ContainsKey(userId))
            _storage[userId] = new List<DateTime>();

        return _storage[userId];
    }

    public void SaveRequest(string userId, DateTime timestamp)
    {
        if (!_storage.ContainsKey(userId))
            _storage[userId] = new List<DateTime>();

        _storage[userId].Add(timestamp);
    }
}
