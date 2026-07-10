using System.IO;

namespace DailyMarketValueGenerator.Common
{
    public static class Constants
    {
        public static readonly string[] TradeCsvRequiredColumns = { "Trade Date", "Currency Amount", "Price Value", "Units" };
        public static readonly string[] PricesCsvRequiredColumns = { "Price Date", "Price Value", };
        public static readonly string[] DailyMarketValueCsvRequiredColumns = { "Market Value Date", "Market Value", "Price Value", "Units" };
        public static readonly string ApplicationCurrentDirectory = Path.GetFullPath(Path.Combine(System.IO.Directory.GetCurrentDirectory(), @"..\..\..\"));
        public static readonly string DecimalRegexPattern = "[^-0-9.]";
        public static readonly string ErrorFilePath = ApplicationCurrentDirectory + @"\DailyMarketValueGenerator\bin\Debug\logs\SygniaError.txt";
        public static readonly string GeneralErrorMessage = "Error while processing the file please refer log file for error.";
        public static readonly string DailyMarkeValueGeneratedMessage = "Daily market value file generated on path:" + Constants.ApplicationCurrentDirectory + "DailyMarketValue_Sample.csv";
    }
}
