using System;
using System.Collections.Generic;

namespace OOP1
{
    internal class Library
    {
        private readonly string _name;
        private readonly Dictionary<string, Book> _books;
        private readonly Dictionary<string, Subscriber> _subscribers;

        public string Name { get { return _name; } }
        public List<Subscriber> Subscribers { get { return new List<Subscriber>(_subscribers.Values); } }

        public Library(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));

            _name = name;

            _books = new Dictionary<string, Book>();
            _subscribers = new Dictionary<string, Subscriber>();
        }

        public void AddBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (_books.ContainsKey(book.Barcode.Barcode))
                throw new BookAlreadyExistsException("The book is already exists in books list");

            _books[book.Barcode.Barcode] = book;
        }

        public void AddBook(Book[] books)
        {
            if (books == null)
                throw new ArgumentNullException(nameof(books));

            foreach (Book book in books)
            {
                if (book == null)
                    throw new ArgumentException("Books array contains a null element", nameof(books));

                if (_books.ContainsKey(book.Barcode.Barcode))
                    throw new BookAlreadyExistsException("The book is already exists in books list");
            }

            foreach (Book book in books)
            {
                _books[book.Barcode.Barcode] = book;
            }
        }

        public void DeleteBook(BookBarcode barcode)
        {
            if (barcode == null)
                throw new ArgumentNullException(nameof(barcode));

            if (!_books.ContainsKey(barcode.Barcode))
                throw new SuchABookDoesNotExistInTheLibraryException("Such a book does not exist in the library");

            _books.Remove(barcode.Barcode);
        }

        public void AddSubscriber(Subscriber subscriber)
        {
            if (subscriber == null)
                throw new ArgumentNullException(nameof(subscriber));

            if (_subscribers.ContainsKey(subscriber.Barcode.Barcode))
                throw new SubscriberAlreadyExistsException("The subscriber is already exists in subscribers list");

            _subscribers[subscriber.Barcode.Barcode] = subscriber;
        }

        public void DeleteSubscriber(Subscriber subscriber)
        {
            if (subscriber == null)
                throw new ArgumentNullException(nameof(subscriber));

            if (!_subscribers.ContainsKey(subscriber.Barcode.Barcode))
                throw new SuchASubscriberDoesNotExistOnTheLibaryException("Such a subscriber does not exist in the library");

            _subscribers.Remove(subscriber.Barcode.Barcode);
        }

        public bool IsSubscriberHaveThisBook(Book book, Subscriber subscriber)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (subscriber == null)
                throw new ArgumentNullException(nameof(subscriber));

            if (!_books.ContainsKey(book.Barcode.Barcode))
                throw new SuchABookDoesNotExistInTheLibraryException("Such a book does not exist in the library");

            if (!_subscribers.ContainsKey(subscriber.Barcode.Barcode))
                throw new SuchASubscriberDoesNotExistOnTheLibaryException("Such a subscriber does not exist in the library");

            return subscriber.IsSubscriberHaveThisBook(book);
        }

        public int CountCopies(string title, Person author)
        {
            int count = 0;

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty", nameof(title));

            if (author == null)
                throw new ArgumentNullException(nameof(author));

            foreach (Book book in _books.Values)
            {
                if (book.Title == title && book.Author.Equals(author) && !book.IsBorrowed)
                    count++;
            }

            return count;
        }

        public void BorrowBook(Book book, Subscriber subscriber)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (subscriber == null)
                throw new ArgumentNullException(nameof(subscriber));

            if (!_books.ContainsKey(book.Barcode.Barcode))
                throw new SuchABookDoesNotExistInTheLibraryException("Such a book does not exist in the library");

            if (!_subscribers.ContainsKey(subscriber.Barcode.Barcode))
                throw new SuchASubscriberDoesNotExistOnTheLibaryException("Such a subscriber does not exist in the library");

            book.Borrow(subscriber);
            subscriber.Borrow(book);
        }

        public void ReturnBook(Book book, DateTime time, Subscriber subscriber)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (subscriber == null)
                throw new ArgumentNullException(nameof(subscriber));

            if (!_books.ContainsKey(book.Barcode.Barcode))
                throw new SuchABookDoesNotExistInTheLibraryException("Such a book does not exist in the library");

            if (!_subscribers.ContainsKey(subscriber.Barcode.Barcode))
                throw new SuchASubscriberDoesNotExistOnTheLibaryException("Such a subscriber does not exist in the library");

            if (time < book.WhenWasBorrowed)
                throw new ArgumentOutOfRangeException(nameof(time), "The book cannot be return before it was borrowed");

            if (time > subscriber.WhenBookHasToBeReturned(book))
                subscriber.AddFine(book);

            book.Return();
            subscriber.Return(book);
        }

        public override string ToString()
        {
            return "Name:" + _name;
        }

        public override bool Equals(object obj)
        {
            Library other = obj as Library;

            if (other == null)
                return false;

            return _name == other._name;
        }

        public override int GetHashCode()
        {
            return _name.GetHashCode();
        }
    }
}