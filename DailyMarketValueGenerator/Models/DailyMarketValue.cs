using DailyMarketValueGenerator.Core;
using System;

namespace DailyMarketValueGenerator.Models
{
    public class DailyMarketValue
    {
        /// <summary>
        /// The MarketValue is determined by the Units * PriceValue,
        /// so will change each day 
        /// </summary>
        /// <value>
        /// The market value date.
        /// </value>
        [CsvColumnName(Name = "Market Value", Order = 4, DataPrefix = "R ")]
        public decimal MarketValue { get; set; }
        /// <summary>
        /// The Price for the given Date 
        /// </summary>
        /// <value>
        /// The price value.
        /// </value>
        [CsvColumnName(Name = "Price Value", Order = 2, DataPrefix = "R ")]
        public decimal PriceValue { get; set; }
        /// <summary>
        /// The total number of units. This will only change as a
        /// result of a Trade.   
        /// </summary>
        /// <value>
        /// The units.
        /// </value>
        [CsvColumnName(Name = "Units", Order = 3)]
        public decimal Units { get; set; }
        /// <summary>
        /// The Date for the Market Value. 
        /// </summary>
        /// <value>
        /// The market value date.
        /// </value>
        [CsvColumnName(Name = "Market Value Date", Order = 1)]
        public DateTime MarketValueDate { get; set; }
    }
}