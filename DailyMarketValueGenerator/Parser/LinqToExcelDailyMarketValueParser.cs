using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using LinqToExcel;
using DailyMarketValueGenerator.Common;
using DailyMarketValueGenerator.Core;
using DailyMarketValueGenerator.Core.Exceptions;
using DailyMarketValueGenerator.Interfaces;
using DailyMarketValueGenerator.Models;

namespace DailyMarketValueGenerator.Parser
{
    /// <summary>
    /// Class holds methods for file parsing
    /// </summary>
    /// <seealso cref="ICsvFileManager{T}.Models.DailyMarketValue}" />
    public class LinqToExcelDailyMarketValueParser : ICsvFileManager<DailyMarketValue>
    {
        /// <summary>
        /// Gets the data from file.
        /// </summary>
        /// <param name="csvFilePath">The CSV file path.</param>
        /// <returns></returns>
        /// <exception cref="InvalidCsvColumnException"></exception>
        public List<DailyMarketValue> GetDataFromFile(string csvFilePath)
        {
            var marketValueFile = new ExcelQueryFactory(csvFilePath);

            var missingColumn = LinqToExcelExtension.GetMissingRequireColumnsInFile(marketValueFile, Constants.DailyMarketValueCsvRequiredColumns);

            if (missingColumn != null && missingColumn.Any())
                throw new InvalidCsvColumnException(string.Join(",", missingColumn), csvFilePath);

            var workSheet = LinqToExcelExtension.GetCsvWorkSheetName(marketValueFile);

            marketValueFile.AddMapping<DailyMarketValue>(x => x.MarketValueDate, DailyMarketValueCsvColumn.MarketValueDate.ToDescription());
            marketValueFile.AddMapping<DailyMarketValue>(x => x.PriceValue, DailyMarketValueCsvColumn.PriceValue.ToDescription());
            marketValueFile.AddMapping<DailyMarketValue>(x => x.Units, DailyMarketValueCsvColumn.Units.ToDescription());
            marketValueFile.AddMapping<DailyMarketValue>(x => x.MarketValue, DailyMarketValueCsvColumn.MarketValue.ToDescription());

            marketValueFile.AddTransformation<DailyMarketValue>(x => x.PriceValue, cellValue => Regex.Replace(cellValue, Constants.DecimalRegexPattern, ""));
            marketValueFile.AddTransformation<DailyMarketValue>(x => x.MarketValue, cellValue => Regex.Replace(cellValue, Constants.DecimalRegexPattern, ""));


            marketValueFile.TrimSpaces = LinqToExcel.Query.TrimSpacesType.Both;
            marketValueFile.StrictMapping = LinqToExcel.Query.StrictMappingType.ClassStrict;

            var dailyMarketValue = marketValueFile.Worksheet<DailyMarketValue>(workSheet).ToList();

            return dailyMarketValue;
        }
    }
}
