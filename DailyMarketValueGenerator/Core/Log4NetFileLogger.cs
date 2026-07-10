using log4net;
using System;
using System.IO;
using DailyMarketValueGenerator.Common;
using DailyMarketValueGenerator.Interfaces;

namespace DailyMarketValueGenerator.Core
{
    public class Log4NetFileLogger : ILogger
    {
        /// <summary>
        /// Clears all log.
        /// </summary>
        public void ClearAllLog()
        {
            File.WriteAllText(Constants.ErrorFilePath, String.Empty);
        }

        /// <summary>
        /// Logs the message.
        /// </summary>
        /// <param name="ex">The ex.</param>
        public void LogMessage(Exception ex)
        {
            //log4net.Config.BasicConfigurator.Configure();
            ILog log = log4net.LogManager.GetLogger(typeof(SygniaGetDailyMaketValueProgram));
            Console.WriteLine("Error while generating market value. Please refer error file on location: " + Constants.ErrorFilePath);
            log.Debug("====Message===");
            log.Error(ex.Message);
            if (ex.InnerException != null)
            {
                log.Debug("====InnerException===");
                log.Error(ex.InnerException.Message);
            }
            log.Debug("====Stack trace===");
            log.Error(ex.StackTrace);
        }
    }
}
