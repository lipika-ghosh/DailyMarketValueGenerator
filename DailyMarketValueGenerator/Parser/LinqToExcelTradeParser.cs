using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using LinqToExcel;
using DailyMarketValueGenerator.Common;
using DailyMarketValueGenerator.Core;
using DailyMarketValueGenerator.Core.Exceptions;
using DailyMarketValueGenerator.Interfaces;
using DailyMarketValueGenerator.Models;

namespace DailyMarketValueGenerator.Services
{
    /// <summary>
    /// Class holds methods for file parsing
    /// </summary>
    /// <seealso cref="ICsvFileManager{T}.Models.Trade}" />
    public class LinqToExcelTradeParser : ICsvFileManager<Trade>
    {
        /// <summary>
        /// Gets the data from file.
        /// </summary>
        /// <param name="csvFilePath">The CSV file path.</param>
        /// <returns></returns>
        /// <exception cref="InvalidCsvColumnException"></exception>
        /// <exception cref="InvalidPriceValueException"></exception>
        /// <exception cref="InvalidCurrencyAmountException"></exception>
        public List<Trade> GetDataFromFile(string csvFilePath)
        {
            var tradeFile = new ExcelQueryFactory(csvFilePath);

            var missingColumn = LinqToExcelExtension.GetMissingRequireColumnsInFile(tradeFile, Constants.TradeCsvRequiredColumns);

            if (missingColumn != null && missingColumn.Any())
                throw new InvalidCsvColumnException(string.Join(",", missingColumn), csvFilePath);

            var workSheet = LinqToExcelExtension.GetCsvWorkSheetName(tradeFile);

            tradeFile.AddMapping<Trade>(x => x.TradeDate, TradeCsvColumn.TradeDate.ToDescription());
            tradeFile.AddMapping<Trade>(x => x.CurrencyAmount, TradeCsvColumn.CurrencyAmount.ToDescription());
            tradeFile.AddMapping<Trade>(x => x.PriceValue, TradeCsvColumn.PriceValue.ToDescription());
            tradeFile.AddMapping<Trade>(x => x.Units, TradeCsvColumn.Units.ToDescription());

            tradeFile.AddTransformation<Trade>(x => x.CurrencyAmount, cellValue => Regex.Replace(cellValue, Constants.DecimalRegexPattern, ""));
            tradeFile.AddTransformation<Trade>(x => x.PriceValue, cellValue => Regex.Replace(cellValue, Constants.DecimalRegexPattern, ""));

            tradeFile.TrimSpaces = LinqToExcel.Query.TrimSpacesType.Both;
            tradeFile.StrictMapping = LinqToExcel.Query.StrictMappingType.ClassStrict;

            var trades = tradeFile.Worksheet<Trade>(workSheet).ToList();

            var negativePricesDate = trades.Where(t => t.PriceValue < 0).Select(t => t.TradeDate).ToArray();
            if (negativePricesDate != null && negativePricesDate.Any())
                throw new InvalidPriceValueException(string.Join(",", negativePricesDate), csvFilePath);
            var invalidCurrencyAmount = trades.Where(t => (t.CurrencyAmount < 0 && t.Units > 0) || (t.CurrencyAmount > 0 && t.Units < 0)).Select(t => t.TradeDate).ToArray();
            if (invalidCurrencyAmount != null && invalidCurrencyAmount.Any())
                throw new InvalidCurrencyAmountException(string.Join(",", invalidCurrencyAmount), csvFilePath);

            return trades;
        }
    }
}
