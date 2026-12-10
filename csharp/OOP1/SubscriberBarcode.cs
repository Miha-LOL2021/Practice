using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    internal class SubscriberBarcode : IBarcode
    {
        private readonly string _barcode;
        private const string CHARACTERS = "abcdefghijklmnopqrstuvwxyz";
        private const int LENGTH_OF_BARCODE = 6;
        private static readonly Random _random = new Random();
        private static HashSet<string> _usedBarcode = new HashSet<string>();
        public string Barcode { get { return _barcode; } }

        public SubscriberBarcode()
        {
            for (int i = 10; i > 0; i--)
            {
                StringBuilder chars = new StringBuilder();

                for (int j = LENGTH_OF_BARCODE; j > 0; j--)
                {
                    char c = CHARACTERS[_random.Next(0, CHARACTERS.Length)];

                    chars.Append(c);
                }

                string barcode = chars.ToString();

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
            SubscriberBarcode other = obj as SubscriberBarcode;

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
