using LinqToExcel;
using DailyMarketValueGenerator.Common;
using DailyMarketValueGenerator.Core;
using DailyMarketValueGenerator.Core.Exceptions;
using DailyMarketValueGenerator.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DailyMarketValueGenerator.Interfaces;

namespace DailyMarketValueGenerator.Services
{
    /// <summary>
    /// Class holds methods for file parsing
    /// </summary>
    /// <seealso cref="ICsvFileManager{T}.Models.Price}" />
    public class LinqToExcelPriceParser : ICsvFileManager<Price>
    {
        /// <summary>
        /// Gets the data from file.
        /// </summary>
        /// <param name="csvFilePath">The CSV file path.</param>
        /// <returns></returns>
        /// <exception cref="InvalidCsvColumnException"></exception>
        /// <exception cref="InvalidPriceValueException"></exception>
        public List<Price> GetDataFromFile(string csvFilePath)
        {
            var priceFile = new ExcelQueryFactory(csvFilePath);

            var missingColumn = LinqToExcelExtension.GetMissingRequireColumnsInFile(priceFile, Constants.PricesCsvRequiredColumns);

            if (missingColumn != null && missingColumn.Any())
                throw new InvalidCsvColumnException(string.Join(",", missingColumn), csvFilePath);

            var workSheet = LinqToExcelExtension.GetCsvWorkSheetName(priceFile);

            priceFile.AddMapping<Price>(x => x.PriceDate, PriceCsvColumn.PriceDate.ToDescription());
            priceFile.AddMapping<Price>(x => x.PriceValue, PriceCsvColumn.PriceValue.ToDescription());

            priceFile.AddTransformation<Price>(x => x.PriceValue, cellValue => Regex.Replace(cellValue, Constants.DecimalRegexPattern, ""));

            priceFile.TrimSpaces = LinqToExcel.Query.TrimSpacesType.Both;
            priceFile.StrictMapping = LinqToExcel.Query.StrictMappingType.ClassStrict;

            var prices = priceFile.Worksheet<Price>(workSheet).ToList();
            var negativePricesDate = prices.Where(t => t.PriceValue < 0).Select(t => t.PriceDate).ToArray();
            if (negativePricesDate != null && negativePricesDate.Any())
                throw new InvalidPriceValueException(string.Join(",", negativePricesDate), csvFilePath);
            return prices;
        }
    }
}
