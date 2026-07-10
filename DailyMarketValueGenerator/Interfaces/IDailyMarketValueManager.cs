using DailyMarketValueGenerator.Models;
using System.Collections.Generic;

namespace DailyMarketValueGenerator.Interfaces
{
    /// <summary>
    /// Contract for getting daily market value
    /// </summary>
    public interface IDailyMarketValueManager
    {
        List<DailyMarketValue> GetDailyMaketValue(List<Price> prices, List<Trade> trades);
    }
}
