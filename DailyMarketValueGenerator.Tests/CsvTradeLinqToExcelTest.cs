using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DailyMarketValueGenerator.Common;
using DailyMarketValueGenerator.Core.Exceptions;
using DailyMarketValueGenerator.Interfaces;
using DailyMarketValueGenerator.Models;
using DailyMarketValueGenerator.Services;

namespace DailyMarketValueGenerator.Tests
{
    /// <summary>
    /// Summary description for CsvTradeLinqToExcel
    /// </summary>
    [TestClass]
    public class CsvTradeLinqToExcelTest
    {
        //Arrange
        readonly ICsvFileManager<Trade> _tradeParse = new LinqToExcelTradeParser();

        [TestMethod]
        [TestCategory("CSV File")]
        [ExpectedException(typeof(InvalidCsvColumnException))]
        public void CsvTrade_LinqParser_Must_Throw_InValid_Column_Exception()
        {
            //Act
            var trades = _tradeParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\5_Trades_Sample_InValid_Column.csv");
        }


        [TestMethod]
        [TestCategory("CSV File1")]
        [ExpectedException(typeof(InvalidPriceValueException))]
        public void CsvTrade_LinqParser_Must_Throw_InValid_Price_Value_Exception()
        {
            //Act
            var trades = _tradeParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\7_Trades_Sample_InValid_PriceValue.csv");
        }

        [TestMethod]
        [TestCategory("CSV File")]
        [ExpectedException(typeof(InvalidCurrencyAmountException))]
        public void CsvTrade_LinqParser_Must_Throw_InValid_Currency_Amount_Exception()
        {
            //Act
            var trades = _tradeParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\6_Trades_Sample_InValid_CurrencyAmount.csv");
        }

        [TestMethod]
        [TestCategory("CSV File")]
        public void CsvTrade_LinqParser_Must_Return_Valid_Data()
        {
            //Act
            var trades = _tradeParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\1_Trades_Sample.csv");
            //Assert
            Assert.IsTrue(trades.Any());
        }
    }
}
