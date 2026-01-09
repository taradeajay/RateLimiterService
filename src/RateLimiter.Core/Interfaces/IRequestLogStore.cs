using System;
using System.Collections.Generic;

namespace RateLimiter.Core.Interfaces;

public interface IRequestLogStore
{
    List<DateTime> GetRequestLog(string userId);
    void SaveRequest(string userId, DateTime timestamp);
}
