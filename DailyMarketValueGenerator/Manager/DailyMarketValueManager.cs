using System.Collections.Generic;
using System.Linq;
using DailyMarketValueGenerator.Core.Exceptions;
using DailyMarketValueGenerator.Interfaces;
using DailyMarketValueGenerator.Models;

namespace DailyMarketValueGenerator.Manager
{
    /// <summary>
    /// Manager class for daily market value
    /// </summary>
    /// <seealso cref="DailyMarketValueGenerator.Interfaces.IDailyMarketValueManager" />
    public class DailyMarketValueManager : IDailyMarketValueManager
    {
        /// <summary>
        /// Gets the daily maket value.
        /// </summary>
        /// <param name="prices">The prices.</param>
        /// <param name="trades">The trades.</param>
        /// <returns></returns>
        /// <exception cref="InvalidPriceValueException">Trade price and Price value for date must match.</exception>
        public List<DailyMarketValue> GetDailyMaketValue(List<Price> prices, List<Trade> trades)
        {
            if (!IsValidPriceValue(prices, trades))
                throw new InvalidPriceValueException("Trade price and Price value for date must match.", string.Empty);
            var dailyMarketValues = new List<DailyMarketValue>();
            var minDate = trades.Min(t => t.TradeDate);
            var maxDate = prices.Max(p => p.PriceDate);
            do
            {
                var dailyMarketValue = new DailyMarketValue() { MarketValueDate = minDate, PriceValue = prices.First(p => p.PriceDate.Date == minDate.Date).PriceValue };

                if (trades.Any(t => t.TradeDate == minDate.Date))
                {
                    var marketValue = dailyMarketValues.LastOrDefault();
                    if (marketValue != null)
                        dailyMarketValue.Units = dailyMarketValues.Count > 0 ? marketValue.Units + trades.Where(t => t.TradeDate.Date == minDate.Date).Sum(tu => tu.Units)
                            : trades.Where(t => t.TradeDate.Date == minDate.Date).Sum(tu => tu.Units);
                }
                else
                    dailyMarketValue.Units = dailyMarketValues.Last().Units;

                dailyMarketValue.MarketValue = decimal.Round(dailyMarketValue.Units * dailyMarketValue.PriceValue, 2);
                dailyMarketValues.Add(dailyMarketValue);
                minDate = minDate.AddDays(1);
            } while (minDate <= maxDate);
            return dailyMarketValues;
        }

        /// <summary>
        /// Determines whether [is valid price value] [the specified prices].
        /// </summary>
        /// <param name="prices">The prices.</param>
        /// <param name="trades">The trades.</param>
        /// <returns></returns>
        private static bool IsValidPriceValue(List<Price> prices, List<Trade> trades)
        {
            return trades.All(t => prices.Any(p => p.PriceDate.Date == t.TradeDate.Date && p.PriceValue == t.PriceValue));
        }
    }
}