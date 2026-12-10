using System;
using System.Numerics;

namespace OOP6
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
            if (value == null)
                throw new ArgumentNullException(paramName);

            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(paramName + " cannot be empty", paramName);

            return value.Trim();
        }

        public static DateTime DateCheck(DateTime value, string paramName)
        {
            if (value > DateTime.Now)
                throw new ArgumentException(paramName + " cannot be in the futer", paramName);

            return value;
        }

        public static T NegativeCheck<T>(T value, string paramName) where T : INumber<T>
        {
            if (T.IsNaN(value))
                throw new ArgumentException(paramName + " cannot be NaN", paramName);

            if (T.IsNegative(value))
                throw new ArgumentException(paramName + " cannot be negative", paramName);

            return value;
        }
    }
}
