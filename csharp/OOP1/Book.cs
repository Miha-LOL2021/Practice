using System;

namespace OOP1
{
    internal class Book
    {
        private readonly string _title;
        private readonly Person _author;
        private readonly int _amountOfPages;
        private readonly string _shortDescription;
        private readonly Genres _genre;
        private readonly string _printingHouse;
        private readonly BookBarcode _barcode;
        private bool _isBorrowed;
        private Subscriber _currentOwner;
        private DateTime _whenWasBorrowed;

        public string Title { get { return _title; } }
        public Person Author { get { return _author; } }
        public int AmountOfPages { get { return _amountOfPages; } }
        public string ShortDescription { get { return _shortDescription; } }
        public Genres Genre { get { return _genre; } }
        public string PrintingHouse { get { return _printingHouse; } }
        public BookBarcode Barcode { get { return _barcode; } }
        public bool IsBorrowed { get { return _isBorrowed; } }
        public Subscriber CurrentOwner { get { return _currentOwner; } }
        public DateTime WhenWasBorrowed { get { if (!_isBorrowed) throw new InvalidOperationException("Cannot get the borrow date of a book that is not borrowed"); return _whenWasBorrowed; } }
       
        public Book(
            string title, 
            Person author, 
            int amountOfPages, 
            string shortDescription, 
            Genres genre, 
            string printingHouse)
        {
            _title = NullOrEmptyCheck(title, nameof(title), "Title cannot be empty");
            _shortDescription = NullOrEmptyCheck(shortDescription, nameof(shortDescription), "Short Description cannot be empty");
            _printingHouse = NullOrEmptyCheck(printingHouse, nameof(printingHouse), "Printing House cannot be empty");
            _amountOfPages = ZeroOrNegativeCheck(amountOfPages, nameof(amountOfPages), "Amount of pages cannot be zero or negative");
            _author = AuthorNullCheck(author, nameof(author));
            _barcode = new BookBarcode();

            _genre = genre;
            _isBorrowed = false;
        }

        public void Borrow(Subscriber subscriber)
        {
            if (_isBorrowed == true)
                throw new InvalidOperationException("Book is already borrowed");

            if (subscriber == null)
                throw new ArgumentNullException(nameof(subscriber));

            _isBorrowed = true;

            _whenWasBorrowed = DateTime.Now;

            _currentOwner = subscriber;
        }
        public void Return()
        {
            if (_isBorrowed == false)
                throw new InvalidOperationException("Book is not borrowed");

            _isBorrowed = false;

            _whenWasBorrowed = default;

            _currentOwner = null;
        }

        public string ShowAllInfoIfBookIsBorrowed()
        {
            return "Title:" + _title +
                ", Author:" + _author +
                ", Amount of pages:" + _amountOfPages +
                ", Short description:" + _shortDescription +
                ", Genre:" + _genre +
                ", Printing house:" + _printingHouse +
                ", Barcode:" + _barcode +
                ", IsBorrowed:" + _isBorrowed +
                ", WhenWasBorrowed:" + WhenWasBorrowed;
        }

        private static Person AuthorNullCheck(Person value, string parameterName)
        {
            if (value == null)
                throw new ArgumentNullException(parameterName);

            return value;
        }

        private static string NullOrEmptyCheck(string value, string parameterName, string message)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(message, parameterName);

            return value;
        }

        private static int ZeroOrNegativeCheck(int value, string parameterName, string message)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(parameterName, message);

            return value;
        }

        public override string ToString()
        {
            return "Title:" + _title +
                ", Author:" + _author +
                ", Amount of pages:" + _amountOfPages +
                ", Short description:" + _shortDescription +
                ", Genre:" + _genre +
                ", Printing house:" + _printingHouse +
                ", Barcode:" + _barcode +
                ", IsBorrowed:" + _isBorrowed;
        }

        public override bool Equals(object obj)
        {
            Book other = obj as Book;

            if (other == null)
                return false;

            return _barcode.Equals(other._barcode);
        }

        public override int GetHashCode()
        {
            return _barcode.GetHashCode();
        }
    }
}