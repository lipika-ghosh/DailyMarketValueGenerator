using System;
using System.Collections.Generic;
using DailyMarketValueGenerator.Interfaces;
using DailyMarketValueGenerator.Models;

namespace DailyMarketValueGenerator.Manager
{
    public class TradeCsvManager : ICsvManager<Trade>
    {
        private readonly ICsvFileManager<Trade> _tradeParse;
        private readonly string _filePath;

        /// <summary>
        /// Initializes a new instance of the <see cref="TradeCsvManager"/> class.
        /// </summary>
        /// <param name="tradeParse">The trade parse.</param>
        /// <param name="filePath">The file path.</param>
        public TradeCsvManager(ICsvFileManager<Trade> tradeParse, string filePath)
        {
            this._tradeParse = tradeParse;
            this._filePath = filePath;
        }

        /// <summary>
        /// Gets the file values.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException">
        /// Please assign valid file service.
        /// or
        /// Please provide valid file path.
        /// </exception>
        public List<Trade> GetFileValues()
        {
            if (_tradeParse == null)
                throw new ArgumentNullException("Please assign valid file service.");
            if (string.IsNullOrWhiteSpace(_filePath))
                throw new ArgumentNullException("Please provide valid file path.");
            return _tradeParse.GetDataFromFile(_filePath);
        }
    }

}
