namespace DailyMarketValueGenerator.Core.Exceptions
{
    public class InvalidCurrencyAmountException : System.IO.IOException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidCurrencyAmountException"/> class.
        /// </summary>
        /// <param name="priceDates">The price dates.</param>
        /// <param name="path">The path.</param>
        public InvalidCurrencyAmountException(string priceDates, string path) : base(string.Format(
               "Currency amount against units for dates '{0}' are invalid in : '{1}' file",
               priceDates,
               path))
        {

        }
    }
}
