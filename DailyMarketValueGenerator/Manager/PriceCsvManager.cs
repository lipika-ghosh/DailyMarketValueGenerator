using System;
using System.Collections.Generic;
using DailyMarketValueGenerator.Interfaces;
using DailyMarketValueGenerator.Models;

namespace DailyMarketValueGenerator.Manager
{
    public class PriceCsvManager : ICsvManager<Price>
    {
        private readonly ICsvFileManager<Price> _priceParse;
        private readonly string _filePath;

        /// <summary>
        /// Initializes a new instance of the <see cref="PriceCsvManager"/> class.
        /// </summary>
        /// <param name="priceParse">The price parse.</param>
        /// <param name="filePath">The file path.</param>
        public PriceCsvManager(ICsvFileManager<Price> priceParse, string filePath)
        {
            this._priceParse = priceParse;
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
        public List<Price> GetFileValues()
        {
            if (_priceParse == null)
                throw new ArgumentNullException("Please assign valid file service.");
            if (string.IsNullOrWhiteSpace(_filePath))
                throw new ArgumentNullException("Please provide valid file path.");
            return _priceParse.GetDataFromFile(_filePath);
        }
    }

}
