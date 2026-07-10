
namespace DailyMarketValueGenerator.Core.Exceptions
{
    public class InvalidFileTypeException : System.IO.IOException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidFileTypeException"/> class.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <param name="acceptedTypeMask">The accepted type mask.</param>
        public InvalidFileTypeException(string path, string acceptedTypeMask) : base(string.Format(
               "File type '{0}' does not fall within the expected range: '{1}'",
               path,
               acceptedTypeMask))
        {

        }
    }
}
