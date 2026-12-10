using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    internal class ID
    {
        private const int MIN_ID_LENGTH = 1;
        private const int MAX_ID_LENGTH = 16;
        private static HashSet<string> _used = new HashSet<string>();
        private static Random _random = new Random();

        public string Value { get; }

        public ID(int IDLength, string characters)
        {
            ErrorCheck.EmptyCheck(characters, nameof(characters));
            ErrorCheck.SmallerCheck(IDLength, MIN_ID_LENGTH, nameof(IDLength));
            ErrorCheck.BiggerCheck(IDLength, MAX_ID_LENGTH, nameof(IDLength));

            for (int i = 10; i > 0; i--)
            {
                StringBuilder BuildingId = new StringBuilder();

                for (int j = IDLength; j > 0; j--)
                {
                    BuildingId.Append(characters[_random.Next(0, characters.Length)]);
                }

                string id = BuildingId.ToString();

                if (_used.Add(id))
                {
                    Value = id;

                    break;
                }
            }

            if (Value == null)
                throw new AllIDIsAlreadyTakenException("All ID is already taken");
        }
    }
}
