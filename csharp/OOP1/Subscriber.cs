using System;
using System.Collections.Generic;

namespace OOP1
{
    internal abstract class Subscriber : Person
    {
        private readonly SubscriberBarcode _barcode;
        private readonly Dictionary<string, Book> _booksThatBorrowedFromTheLibrary;
        private double _amountOfFines = 0;

        public SubscriberBarcode Barcode { get { return _barcode; } }
        public double AmountOfFines { get { return _amountOfFines; } }
        protected virtual double PenaltyRate { get { return 4.33; } }
        public virtual int LoanPeriod { get { return 14; } }


        protected Subscriber(string name, string familyName, DateTime birthDate) : base(name, familyName, birthDate)
        {
            _barcode = new SubscriberBarcode();

            _booksThatBorrowedFromTheLibrary = new Dictionary<string, Book>();
        }

        public void AddFine(Book book)
        {
            _amountOfFines += (PenaltyRate + (double)book.Genre);
        }

        public void Borrow(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (_booksThatBorrowedFromTheLibrary.ContainsKey(book.Barcode.Barcode))
                throw new BookAlreadyExistsException("The book is already exists in the borrowed books list");

            _booksThatBorrowedFromTheLibrary[book.Barcode.Barcode] = book;
        }

        public void Return(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (!_booksThatBorrowedFromTheLibrary.ContainsKey(book.Barcode.Barcode))
                throw new SuchABookDoesNotExistInTheLibraryException("Such a book does not exist in the borrowed books list");

            _booksThatBorrowedFromTheLibrary.Remove(book.Barcode.Barcode);
        }

        public bool IsSubscriberHaveThisBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (!book.IsBorrowed)
                throw new InvalidOperationException("Cannot get the info of is subscriber have this book of a book that is not borrowed");

            if (_booksThatBorrowedFromTheLibrary.ContainsKey(book.Barcode.Barcode))
                return true;

            return false;
        }

        public DateTime WhenBookHasToBeReturned(Book book)
        {
            return book.WhenWasBorrowed.AddDays(LoanPeriod);
        }

        public override string ToString()
        {
            return "(Name:" + _name + ", Family name:" + _familyName + ", Birth date:" + _birthDate + "Barcode:" + _barcode.Barcode + ", AmountOfFines:)" + _amountOfFines;
        }
    }
}