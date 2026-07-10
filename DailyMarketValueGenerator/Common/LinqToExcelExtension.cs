using LinqToExcel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DailyMarketValueGenerator.Common
{
    public static class LinqToExcelExtension
    {
        /// <summary>
        /// Gets the name of the CSV work sheet.
        /// </summary>
        /// <param name="csv">The CSV.</param>
        /// <returns></returns>
        /// <exception cref="ApplicationException">Unable to extract data. The file contains no data</exception>
        public static string GetCsvWorkSheetName(ExcelQueryFactory csv)
        {
            var workSheetName = csv.GetWorksheetNames().FirstOrDefault();
            if (string.IsNullOrEmpty(workSheetName))
            {
                var worksheet = csv.Worksheet();
                if (worksheet == null)
                {
                    throw new ApplicationException("Unable to extract data. The file contains no data");
                }
            }
            return workSheetName;
        }

        /// <summary>
        /// Gets the columns from CSV.
        /// </summary>
        /// <param name="csv">The CSV.</param>
        /// <returns></returns>
        /// <exception cref="ApplicationException">
        /// Unable to extract data. The file contains no data
        /// or
        /// Unable to extract data. The file contains no rows
        /// </exception>
        public static string[] GetColumnsFromCsv(ExcelQueryFactory csv)
        {
            //For CSV files there are not worksheet names
            var worksheet = csv.Worksheet();
            if (worksheet == null)
            {
                throw new ApplicationException("Unable to extract data. The file contains no data");
            }
            var row = worksheet.FirstOrDefault();
            if (row == null)
            {
                throw new ApplicationException("Unable to extract data. The file contains no rows");
            }

            return row.ColumnNames.ToArray();
        }

        /// <summary>
        /// Gets the missing require columns in file.
        /// </summary>
        /// <param name="csv">The CSV.</param>
        /// <param name="expectedColumn">The expected column.</param>
        /// <returns></returns>
        public static List<string> GetMissingRequireColumnsInFile(ExcelQueryFactory csv, string[] expectedColumn)
        {
            var columnNames = LinqToExcelExtension.GetColumnsFromCsv(csv);
            var missingColumns = expectedColumn.Except(columnNames).ToList();
            return missingColumns;
        }
    }
}
