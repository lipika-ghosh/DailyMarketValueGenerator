using DailyMarketValueGenerator.Core.Exceptions;
using System;
using System.IO;

namespace DailyMarketValueGenerator.Helper
{
    public static class FileHelper
    {
        /// <summary>
        /// Determines whether [is validate CSV file] [the specified CSV file path].
        /// </summary>
        /// <param name="csvFilePath">The CSV file path.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException">Please give prices file path.</exception>
        /// <exception cref="InvalidFileTypeException">*.csv</exception>
        /// <exception cref="FileNotFoundException">File not found</exception>
        public static bool IsValidateCsvFile(string csvFilePath)
        {
            if (string.IsNullOrWhiteSpace(csvFilePath))
                throw new ArgumentNullException("Please give prices file path.");
            else if (!csvFilePath.EndsWith(".csv"))
                throw new InvalidFileTypeException(csvFilePath, "*.csv");
            else if (!File.Exists(csvFilePath))
                throw new FileNotFoundException("File not found");
            return true;
        }
    }
}
