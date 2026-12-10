using System;

namespace OOP4
{
    internal sealed class CreditCard
    {
        private Random _random = new Random();

        private const int CARD_NUMBER_LENGTH = 16;
        private const int CVV_LENGTH = 3;
        private const int MAX_CVV_VALUE = 1000;
        private const int FOR_HOW_MANY_YEARS_CARD_VALID = 10;

        public string CardNumber { get; }
        public DateTime Validity { get; }
        public string CVV { get; }
        public string OwnerName { get; }

        public CreditCard(string ownerName)
        {
            ErrorCheck.EmptyCheck(ownerName, nameof(ownerName));

            Id cardNumber = new Id("0123456789", CARD_NUMBER_LENGTH);
            string cvv = _random.Next(MAX_CVV_VALUE).ToString("D" + CVV_LENGTH);
            DateTime validity = DateTime.Now.AddYears(FOR_HOW_MANY_YEARS_CARD_VALID);

            OwnerName = ownerName;
            CardNumber = cardNumber.Value;
            CVV = cvv;
            Validity = validity;
        }

        public override string ToString()
        {
            return $"Owner {OwnerName}, Card number:{CardNumber}, CVV:{CVV}, Validity:{Validity.ToString("d")}";
        }

        public override bool Equals(object obj)
        {
            CreditCard other = obj as CreditCard;

            if (other == null)
                return false;

            return CardNumber == other.CardNumber;
        }

        public override int GetHashCode()
        {
            return CardNumber.GetHashCode();
        }
    }
}
