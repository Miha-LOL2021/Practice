using System;
using System.Windows.Markup;

namespace OOP4
{
    internal static class ErrorCheck
    {
        public static T NullCheck<T>(T value, string paramName) where T : class
        {
            if (value == null)
                throw new ArgumentNullException(paramName);

            return value;
        }

        public static string EmptyCheck(string value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(paramName + " cannot be empty", paramName);

            return value;
        }

        public static double SmallerCheck(double value, double secondValue, string paramName)
        {
            if (value < secondValue)
                throw new ArgumentOutOfRangeException(paramName, paramName + " cannot be smaller than " + secondValue);

            return value;
        }

        public static double BiggerCheck(double value, double secondValue, string paramName)
        {
            if (value > secondValue)
                throw new ArgumentOutOfRangeException(paramName, paramName + " cannot be bigger than " + secondValue);

            return value;
        }

        public static string MailCheck(string value, int minMailLength, int maxMailLength, string endOfMail, string paramName)
        {
            EmptyCheck(value, paramName);
            SmallerCheck(value.Length, minMailLength, paramName);
            BiggerCheck(value.Length, maxMailLength, paramName);

            if (!value.EndsWith(endOfMail, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException(paramName + " Must end with " + endOfMail, paramName);

            return value;
        }

        public static DateTime DateCheck(DateTime value, int minDate, int maxDate, string paramName)
        {
            if (value > DateTime.Now)
                throw new ArgumentException(paramName, paramName + " cannot be in the future");

            TimeSpan diff = DateTime.Now - value;

            ErrorCheck.SmallerCheck(diff.TotalDays, minDate, paramName);
            ErrorCheck.BiggerCheck(diff.TotalDays, maxDate, paramName);

            return value;
        }
    }
}
