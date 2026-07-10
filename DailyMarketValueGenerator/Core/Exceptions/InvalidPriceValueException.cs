namespace DailyMarketValueGenerator.Core.Exceptions
{
    public class InvalidPriceValueException : System.IO.IOException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidPriceValueException"/> class.
        /// </summary>
        /// <param name="priceDates">The price dates.</param>
        /// <param name="path">The path.</param>
        public InvalidPriceValueException(string priceDates, string path) : base(string.Format(
               "Price value for date '{0}' must be positive in : '{1}' file",
               priceDates,
               path))
        {

        }
    }
}
