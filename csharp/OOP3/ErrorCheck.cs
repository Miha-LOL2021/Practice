using System;

namespace OOP3
{
    internal static class ErrorCheck
    {
        public static T NullCheck <T>(T value, string paramName) where T : class
        {
            if (value == null)
                throw new ArgumentNullException(paramName);

            return value;
        }

        public static string EmptyCheck(string value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(paramName + " cannot be empty ", paramName);

            return value;
        }

        public static double SmallerCheck(double value, double secondValue, string paramName)
        {
            if (value < secondValue)
                throw new ArgumentOutOfRangeException(paramName, paramName + " cannot be less than " + secondValue);

            return value;
        }

        public static double BiggerCheck(double value, double secondValue, string paramName)
        {
            if (value > secondValue)
                throw new ArgumentOutOfRangeException(paramName, paramName + " cannot be large than " + secondValue);

            return value;
        }
    }
}
