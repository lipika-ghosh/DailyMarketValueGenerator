using Microsoft.VisualStudio.TestTools.UnitTesting;
using DailyMarketValueGenerator.Common;
using DailyMarketValueGenerator.Core;
using DailyMarketValueGenerator.Core.Exceptions;
using DailyMarketValueGenerator.Interfaces;
using DailyMarketValueGenerator.Manager;
using DailyMarketValueGenerator.Models;
using DailyMarketValueGenerator.Parser;
using DailyMarketValueGenerator.Services;

namespace DailyMarketValueGenerator.Tests
{
    /// <summary>
    /// Summary description for CsvDailyMarketValue
    /// </summary>
    [TestClass]
    public class CsvDailyMarketValueWithLinqParseTest
    {
        //Arrange
        readonly ICsvFileManager<Trade> _tradeParse = new LinqToExcelTradeParser();
        readonly ICsvFileManager<Price> _priceParse = new LinqToExcelPriceParser();
        readonly ICsvFileManager<DailyMarketValue> _dailyMarketValueParse = new LinqToExcelDailyMarketValueParser();
        readonly IDailyMarketValueManager _dailyMarketValueManager = new DailyMarketValueManager();

        [TestMethod]
        [TestCategory("CSV File")]
        public void CsvTrade_Must_Have_Valid_DailyMarketValue_Output()
        {
            //Act
            var trades = _tradeParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\1_Trades_Sample.csv");
            var prices = _priceParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\1_Prices_Sample.csv");
            var dailyMarketValues = _dailyMarketValueParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\1_DailyMarketValue_Sample.csv");
            var dailyMarketValuesCsv = CsvGenerator.GetCsv(dailyMarketValues);

            var calculatedDailyMarketValues = _dailyMarketValueManager.GetDailyMaketValue(prices, trades);
            var calculatedDailyMarketValuesCsv = CsvGenerator.GetCsv(calculatedDailyMarketValues);

            //Assert
            Assert.IsTrue(dailyMarketValuesCsv == calculatedDailyMarketValuesCsv);
        }

        [TestMethod]
        [TestCategory("CSV File")]
        [ExpectedException(typeof(InvalidPriceValueException))]
        public void CsvTrade_CsvPrice_PriceValue_Must_Match_For_PriceDate()
        {
            //Act
            var trades = _tradeParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\2_Trades_Sample_UnMatched_PriceValue.csv");
            var prices = _priceParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\2_Prices_Sample_UnMatched_PriceValue.csv");
            var calculatedDailyMarketValues = _dailyMarketValueManager.GetDailyMaketValue(prices, trades);
        }
    }
}
