using System;

namespace OOP2
{
    internal class Parcel
    {
        private const string ID_CHARACTERS = "abcdefghijklmnopqrstuvwxyz0123456789";
        private const double EXTRA_FOR_CUSTOM = 5;
        private const double VOLUME_MULTIPLIER = 0.1;

        private static int _counter;

        public Product Product { get; }
        public Address SourceAddress { get; }
        public Address DestinationAddress { get; }
        public Client SourceClient { get; }
        public Client DestinationClient { get; }
        public BoxSize BoxSize { get; }
        public char Zone { get; }
        public string ID { get; }
        public static int Counter { get { return _counter; } }


        public Parcel(Product product, Client sourceClient, Client destinationClient)
        {
            ID id = new ID(6, ID_CHARACTERS);

            Product = ErrorCheck.NullCheck(product, nameof(product));
            SourceClient = ErrorCheck.NullCheck(sourceClient, nameof(sourceClient));
            DestinationClient = ErrorCheck.NullCheck(destinationClient, nameof(destinationClient));
            SourceAddress = sourceClient.Address;
            DestinationAddress = destinationClient.Address;
            BoxSize = ChooseBox(Product);
            Zone = ChooseZone(destinationClient);
            ID = id.Value;
            _counter++;

            DestinationClient.AddDebt(GetPrice());
        }

        private BoxSize ChooseBox(Product product)
        {
            if (product.Volume <= 10)
                return BoxSize.Small;

            if (product.Volume <= 25)
                return BoxSize.Medium;

            if (product.Volume <= 100)
                return BoxSize.Large;

            return BoxSize.Custom(product.Volume);
        }

        public char ChooseZone(Client client)
        {
            return char.ToUpperInvariant(client.Address.Country[0]);
        }

        public double GetPrice()
        {
            double price = Product.Price + VOLUME_MULTIPLIER * BoxSize.Value;
            double discount = DestinationClient.GetDiscount();

            if (BoxSize.Value > 100)
                price += EXTRA_FOR_CUSTOM;

            return price - price * discount;
        }

        public override string ToString()
        {
            return "Product name:" + Product.Name +
                    ", Source country:" + SourceAddress.Country +
                    ", Destination country:" + DestinationAddress.Country +
                    ", Price:$" + GetPrice();
        }

        public override bool Equals(object obj)
        {
            Parcel other = obj as Parcel;

            if (other == null)
                return false;

            return Product.Equals(other.Product) &&
                SourceAddress.Equals(other.SourceAddress) &&
                DestinationAddress.Equals(other.DestinationAddress) &&
                SourceClient.Equals(other.SourceClient) &&
                DestinationClient.Equals(other.DestinationClient);
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Product.GetHashCode();
            hash = hash * 31 + SourceAddress.GetHashCode();
            hash = hash * 31 + DestinationAddress.GetHashCode();
            hash = hash * 31 + SourceClient.GetHashCode();
            hash = hash * 31 + DestinationClient.GetHashCode();
            return hash;
        }
    }
}
