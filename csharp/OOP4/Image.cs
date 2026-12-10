using System;
using System.Collections.Generic;
using System.Text;

namespace OOP4
{
    internal sealed class Image
    {
        private const int ID_LENGTH = 8;
        private const int MAX_RGB_VALUE = 256;
        private const int IMAGE_RESOLUTION = 16;

        private Random _random = new Random();
        private string[][] _pixels;

        public string Id { get; }
        public IReadOnlyList<string[]> Pixels => _pixels;

        public Image()
        {
            _pixels = new string[IMAGE_RESOLUTION][];
            
            for (int i = 0; i < IMAGE_RESOLUTION; i++)
            {
                Id id = new Id("0123456789", ID_LENGTH);
                Id = id.Value;

                _pixels[i] = new string[IMAGE_RESOLUTION];

                for (int j = 0; j < IMAGE_RESOLUTION; j++)
                {
                    _pixels[i][j] = $"\u001b[38;2;{_random.Next(MAX_RGB_VALUE)};{_random.Next(MAX_RGB_VALUE)};{_random.Next(MAX_RGB_VALUE)}m██\u001b[0m";
                }
            }
        }

        public override string ToString()
        {
            StringBuilder str = new StringBuilder();

            foreach (string[] i in _pixels)
            {
                foreach (string j in i)
                {
                    str.Append(j);
                }

                str.Append("\n");
            }

            return str.ToString();
        }

        public override bool Equals(object obj)
        {
            Image other = obj as Image;

            if (other == null)
                return false;

            return Id == other.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
