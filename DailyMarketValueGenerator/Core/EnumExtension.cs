using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace DailyMarketValueGenerator.Core
{
    public static class EnumExtension
    {
        /// <summary>
        /// Returns enum description.
        /// </summary>
        /// <typeparam name="TEnum">The type of the enum.</typeparam>
        /// <param name="enumValue">The enum value.</param>
        /// <returns></returns>
        public static string ToDescription<TEnum>(this TEnum enumValue) where TEnum : struct
        {
            var fieldType = enumValue.GetType();
            var fi = fieldType.IsEnum ? fieldType.GetFields().Single(objField => objField.GetValue(enumValue).ToString() == enumValue.ToString()) : enumValue.GetType().GetField(enumValue.ToString());
            if (fi == null)
                return enumValue.ToString();
            var attributes =
                (DescriptionAttribute[]) fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes.Length > 0)
                return attributes[0].Description;
            return enumValue.ToString();
        }
    }
}