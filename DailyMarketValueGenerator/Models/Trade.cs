using System;

namespace DailyMarketValueGenerator.Models
{
    public class Trade
    {
        /// <summary>
        /// The date on which the trade was made
        /// </summary>
        /// <value>
        /// The trade date.
        /// </value>
        public DateTime TradeDate { get; set; }

        /// <summary>
        /// The amount of money invested (or disinvested)
        /// </summary>
        /// <value>
        /// The currency amount.
        /// </value>
        public decimal CurrencyAmount { get; set; }

        /// <summary>
        /// The number of units purchased.          
        /// This should always equal the CurrencyValue/Price
        /// </summary>
        /// <value>
        /// The units.
        /// </value>
        public decimal Units { get; set; }

        /// <summary>
        /// The price at which the units were purchased.
        /// </summary>
        /// <value>
        /// The price value.
        /// </value>
        public decimal PriceValue { get; set; }
    }
}