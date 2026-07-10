using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DailyMarketValueGenerator.Common;
using DailyMarketValueGenerator.Core;
using DailyMarketValueGenerator.Helper;
using DailyMarketValueGenerator.Interfaces;
using DailyMarketValueGenerator.Manager;
using DailyMarketValueGenerator.Models;
using DailyMarketValueGenerator.Services;

namespace DailyMarketValueGenerator
{
    public class SygniaGetDailyMaketValueProgram
    {
        static readonly ILogger _logger = new Log4NetFileLogger();

        /// <summary>
        /// Mains the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        static void Main(string[] args)
        {
            #region Declaration
            var trades = new List<Trade>();
            var prices = new List<Price>();
            IDailyMarketValueManager dailyMarketValueManager = new DailyMarketValueManager();
            #endregion

            try
            {
                _logger.ClearAllLog();               

                ICsvFileManager<Trade> tradeParse = new LinqToExcelTradeParser();
                ICsvFileManager<Price> priceParse = new LinqToExcelPriceParser();

                Console.WriteLine("Please enter valid trade file path.");
                var tradeFilePath = Console.ReadLine();
                if (FileHelper.IsValidateCsvFile(tradeFilePath))
                    trades = new TradeCsvManager(tradeParse, tradeFilePath).GetFileValues();

                Console.WriteLine("Please enter valid price file path.");
                var priceFilePath = Console.ReadLine();
                if (FileHelper.IsValidateCsvFile(priceFilePath))
                    prices = new PriceCsvManager(priceParse, priceFilePath).GetFileValues();

                #region Generate Daily market value from trades and prices

                var dailyMarketValues = dailyMarketValueManager.GetDailyMaketValue(prices, trades);
                if (dailyMarketValues != null && dailyMarketValues.Any())
                {
                    var csv = CsvGenerator.GetCsv(dailyMarketValues);
                    File.WriteAllText(Constants.ApplicationCurrentDirectory + "DailyMarketValue_Sample.csv", csv);
                    Console.WriteLine(Constants.DailyMarkeValueGeneratedMessage);
                }
                else
                    Console.WriteLine("Daily market value not generated.");
                #endregion

            }
            catch (Exception ex)
            {
                LogException(_logger, ex);
                Console.WriteLine(Constants.GeneralErrorMessage);
            }
            Console.WriteLine("Please enter any key to exit:");
            Console.ReadLine();
        }

        /// <summary>
        /// Logs the exception.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="ex">The ex.</param>
        private static void LogException(ILogger logger, Exception ex)
        {
            logger.LogMessage(ex);
        }
    }
}
