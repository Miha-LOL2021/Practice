using System;
using System.Collections.Generic;

namespace OOP1
{
    internal class BookBarcode : IBarcode
    {
        private readonly string _barcode;
        private const int MAX_RANDOM_NUMBER = 1000000;
        private const int LENGTH_OF_BARCODE = 6;
        private static readonly Random _random = new Random();
        private static HashSet<string> _usedBarcode = new HashSet<string>();

        public string Barcode { get { return _barcode; } }

        public BookBarcode()
        {
            for (int i = 10; i > 0; i--)
            {
                string barcode = _random.Next(0, MAX_RANDOM_NUMBER).ToString("D" + LENGTH_OF_BARCODE);

                if (_usedBarcode.Add(barcode))
                {
                    _barcode = barcode;

                    break;
                }
            }

            if (_barcode == null)
                throw new InvalidOperationException("All barcode already taken");
        }

        public override string ToString()
        {
            return "Barcode:" + _barcode;
        }

        public override bool Equals(object obj)
        {
            BookBarcode other = obj as BookBarcode;

            if (other == null)
                return false;

            return _barcode == other._barcode;
        }

        public override int GetHashCode()
        {
            return _barcode.GetHashCode();
        }
    }
}