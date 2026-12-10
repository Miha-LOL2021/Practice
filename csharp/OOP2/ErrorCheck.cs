using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace OOP2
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
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException(paramName + " cannot be empty ", paramName);

            return value;
        }

        public static void BiggerCheck(double value, double secondValue, string paramName)
        {
            if (value > secondValue)
                throw new ArgumentOutOfRangeException(paramName, paramName + " cannot be larger than " + secondValue);
        }

        public static void SmallerCheck(double value, double secondValue, string paramName)
        {
            if (value < secondValue)
                throw new ArgumentOutOfRangeException(paramName, paramName + " cannot be less than " + secondValue);
        }
    }
}
