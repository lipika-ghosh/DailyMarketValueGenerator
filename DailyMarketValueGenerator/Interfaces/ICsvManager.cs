using System.Collections.Generic;

namespace DailyMarketValueGenerator.Interfaces
{
    /// <summary>
    /// Contract for CSV File Manager
    /// </summary>
    public interface ICsvManager<T> where T : class
    {
        List<T> GetFileValues();
    }
}
