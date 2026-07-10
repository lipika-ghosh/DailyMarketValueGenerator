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
    public class CsvPriceLinqToExcelTest
    {
        readonly ICsvFileManager<Price> _priceParse = new LinqToExcelPriceParser();

        [TestMethod]
        [TestCategory("CSV File")]
        [ExpectedException(typeof(InvalidCsvColumnException))]
        public void CsvPrice_LinqParser_Must_Throw_InValid_Column_Exception()
        {
            //Assert
            var prices = _priceParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\3_Prices_Sample_InValid_Column.csv");
        }


        [TestMethod]
        [TestCategory("CSV File")]
        [ExpectedException(typeof(InvalidPriceValueException))]
        public void CsvPrice_LinqParser_Must_Throw_InValid_Price_Value_Exception()
        {
            //Assert
            var prices = _priceParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\4_Prices_Sample_InValid_PriceValue.csv");
        }

        [TestMethod]
        [TestCategory("CSV File")]
        public void CsvPrice_LinqParser_Must_Return_Valid_Data()
        {
            //Act
            var prices = _priceParse.GetDataFromFile(Constants.ApplicationCurrentDirectory + @"docs\IntegratedUnitTestFiles\1_Prices_Sample.csv");
            //Assert
            Assert.IsTrue(prices.Any());
        }
    }
}
