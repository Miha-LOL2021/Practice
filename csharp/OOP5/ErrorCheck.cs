using System;

namespace OOP5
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
            if (value.IsWhiteSpace())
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

        public static DateTime DateCheck(DateTime value, double minYearFromNow, string paramName)
        {
            if (value > DateTime.Now)
                throw new ArgumentException(paramName + " cannot be in the future", paramName);

            TimeSpan diff = DateTime.Now - value;

            ErrorCheck.BiggerCheck(diff.TotalDays / 365, minYearFromNow, paramName);

            return value;
        }

        public static string MailCheck(string mail, string mailEnd, string paramName)
        {
            if (!mail.EndsWith(mailEnd, StringComparison.OrdinalIgnoreCase))
                throw new InvalidMailEndingException(paramName + " must have to end with " + mailEnd, paramName);

            return mail;
        }
    }
}
