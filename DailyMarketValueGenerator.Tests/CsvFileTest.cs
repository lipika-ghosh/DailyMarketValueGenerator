using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DailyMarketValueGenerator.Common;
using DailyMarketValueGenerator.Core.Exceptions;
using DailyMarketValueGenerator.Helper;

namespace DailyMarketValueGenerator.Tests
{
    /// <summary>
    /// Summary description for CsvFile
    /// </summary>
    [TestClass]
    public class CsvFileTest
    {
        [TestMethod]
        [TestCategory("CSV File")]
        [ExpectedException(typeof(System.ArgumentNullException))]
        public void CsvFile_Must_Valid_CSV_FilePath()
        {
            //Act
            var actual = FileHelper.IsValidateCsvFile(""); 
            //Assert
            Assert.AreNotEqual(true, actual);
        }

        [TestMethod]
        [TestCategory("CSV File")]
        [ExpectedException(typeof(InvalidFileTypeException))]
        public void CsvFile_Must_Valid_CSV_File()
        {
            //Act
            var actual = FileHelper.IsValidateCsvFile("E:\\DFd.cdsf");
            //Assert
            Assert.AreNotEqual(true, actual);
        }

        [TestMethod]
        [TestCategory("CSV File")]
        [ExpectedException(typeof(FileNotFoundException))]
        public void CsvFile_Must_Exists()
        {
            //Act
            var actual = FileHelper.IsValidateCsvFile("E:\\DFd.csv");
            //Assert
            Assert.AreNotEqual(true, actual);
        }

        [TestMethod]
        [TestCategory("CSV File")]
        public void CsvFile_Must_Valid_Csv()
        {
            //Assert
            Assert.IsTrue(FileHelper.IsValidateCsvFile(Constants.ApplicationCurrentDirectory + @"docs\Trades_Sample.csv"));
        }
    }
}
