namespace DailyMarketValueGenerator.Core.Exceptions
{
    public class InvalidCsvColumnException : System.IO.IOException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidCsvColumnException"/> class.
        /// </summary>
        /// <param name="missingColumn">The missing column.</param>
        /// <param name="path">The path.</param>
        public InvalidCsvColumnException(string missingColumn, string path) : base(string.Format(
               "'{0}' columns missing in file: '{1}'",
               missingColumn,
               path))
        {

        }
    }

}
