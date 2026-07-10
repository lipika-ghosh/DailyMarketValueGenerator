using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace DailyMarketValueGenerator.Core
{
    public static class CsvGenerator
    {
        /// <summary>
        /// Generate a CSV as a string from a list
        /// of objects that have the CsvColumnNameAttribute
        /// applied
        /// </summary>
        public static string GetCsv<T>(List<T> csvDataObjects)
        {
            PropertyInfo[] propertyInfos = typeof(T).GetProperties();
            var sb = new StringBuilder();
            sb.AppendLine(GetCsvHeaderSorted(propertyInfos));
            csvDataObjects.ForEach(d => sb.AppendLine(GetCsvDataRowSorted(d, propertyInfos)));
            return sb.ToString();
        }

        /// <summary>
        /// Gets the CSV data row sorted.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="csvDataObject">The CSV data object.</param>
        /// <param name="propertyInfos">The property infos.</param>
        /// <returns></returns>
        private static string GetCsvDataRowSorted<T>(T csvDataObject, PropertyInfo[] propertyInfos)
        {
            IEnumerable<string> valuesSorted = propertyInfos
                .Select(x => new
                {
                    Value = x.GetValue(csvDataObject, null),
                    Attribute = (CsvColumnNameAttribute)Attribute.GetCustomAttribute(x, typeof(CsvColumnNameAttribute), false)
                })
                .Where(x => x.Attribute != null && x.Attribute.Export)
                .OrderBy(x => x.Attribute.Order)
                .Select(x => GetPropertyValueAsString(x.Value, x.Attribute));
            return String.Join(",", valuesSorted);
        }

        /// <summary>
        /// Gets the CSV header sorted.
        /// </summary>
        /// <param name="propertyInfos">The property infos.</param>
        /// <returns></returns>
        private static string GetCsvHeaderSorted(PropertyInfo[] propertyInfos)
        {
            IEnumerable<string> headersSorted = propertyInfos
                .Select(x => (CsvColumnNameAttribute)Attribute.GetCustomAttribute(x, typeof(CsvColumnNameAttribute), false))
                .Where(x => x != null && x.Export)
                .OrderBy(x => x.Order)
                .Select(x => x.Name);
            return String.Join(",", headersSorted);
        }

        /// <summary>
        /// Gets the property value as string.
        /// </summary>
        /// <param name="propertyValue">The property value.</param>
        /// <param name="csvColumnNameAttribute">The CSV column name attribute.</param>
        /// <returns></returns>
        private static string GetPropertyValueAsString(object propertyValue, CsvColumnNameAttribute csvColumnNameAttribute)
        {
            string propertyValueString;

            if (propertyValue == null)
                propertyValueString = "";
            else if (propertyValue is DateTime)
                propertyValueString = ((DateTime)propertyValue).ToString("yyyy-MM-dd");
            else if (propertyValue is int)
                propertyValueString = propertyValue.ToString();
            else if (propertyValue is float)
                propertyValueString = ((float)propertyValue).ToString("#.####"); // format as you need it
            else if (propertyValue is double)
                propertyValueString = ((double)propertyValue).ToString("#.####"); // format as you need it
            else if (propertyValue is decimal)
                propertyValueString = ((decimal)propertyValue).ToString("f2"); // format as you need it
            else // treat as a string
                propertyValueString = @"""" + propertyValue.ToString().Replace(@"""", @"""""") + @""""; // quotes with 2 quotes

            if (csvColumnNameAttribute != null && !string.IsNullOrWhiteSpace(csvColumnNameAttribute.DataPrefix))
                propertyValueString = csvColumnNameAttribute.DataPrefix + propertyValueString;
            if (csvColumnNameAttribute != null && !string.IsNullOrWhiteSpace(csvColumnNameAttribute.DataSuffix))
                propertyValueString += csvColumnNameAttribute.DataPrefix;
            return propertyValueString;
        }
    }
}
