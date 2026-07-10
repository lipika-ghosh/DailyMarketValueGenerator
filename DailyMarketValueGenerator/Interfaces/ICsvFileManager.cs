using System.Collections.Generic;

namespace DailyMarketValueGenerator.Interfaces
{
    /// <summary>
    /// Csv File Service
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ICsvFileManager<T> where T : class
    {
        List<T> GetDataFromFile(string filePath);
    }
}
