using System;

namespace DailyMarketValueGenerator.Interfaces
{
    public interface ILogger
    {
        void LogMessage(Exception ex);

        void ClearAllLog();
    }
}
