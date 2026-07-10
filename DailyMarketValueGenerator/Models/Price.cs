using System;

namespace DailyMarketValueGenerator.Models
{
    public class Price
    {

        /// <summary>
        /// The date for the price 
        /// </summary>
        /// <value>
        /// The price date.
        /// </value>
        public DateTime PriceDate { get; set; }


        /// <summary>
        /// The currency value for the price on the given date. 
        /// </summary>
        /// <value>
        /// The price value.
        /// </value>
        public decimal PriceValue { get; set; }   
    }
}