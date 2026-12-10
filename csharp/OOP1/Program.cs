using System;

namespace OOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Person gregory = new Author("Gregory", "Grant", new DateTime(2001, 1, 1));

                Person bob = new Author("Bob", "David", new DateTime(2002, 2, 2));

                Book twoCats = new Book("Two Cats",
                    gregory,
                    56,
                    "Story about two cats",
                    Genres.Romance,
                    "Printing house of Jacob");

                Book frogyBob = new Book("Frogy Bob",
                    bob,
                    56,
                    "Story about Frogy Bob",
                    Genres.Biography,
                    "Printing house of Jacob");

                Book frogyBob2 = new Book("Frogy Bob",
                    bob,
                    56,
                    "Story about Frogy Bob",
                    Genres.Biography,
                    "Printing house of Jacob");

                Book deepOceans = new Book("Deep Oceans",
                    gregory,
                    120,
                    "Story about the deep oceans",
                    Genres.NonFiction,
                    "Printing house of Jacob");

                Library library = new Library("Library of Owen");

                library.AddBook(twoCats);
                library.AddBook([frogyBob, frogyBob2]);
                library.AddBook(deepOceans);

                Console.WriteLine("In the library " + library.CountCopies(frogyBob.Title, frogyBob.Author) + " copy of books with title '" + frogyBob.Title + "' and author " + frogyBob.Author.FullName);

                library.DeleteBook(frogyBob2.Barcode);

                Console.WriteLine();

                Console.WriteLine("In the library " + library.CountCopies(frogyBob.Title, frogyBob.Author) + " copy of books with title '" + frogyBob.Title + "' and author " + frogyBob.Author.FullName);

                Console.WriteLine();

                Subscriber owen = new BasicSubscriber("Owen", "Avid", new DateTime(2002, 2, 2));

                Subscriber dana = new StudentSubscriber("Dana", "Cohen", new DateTime(2004, 5, 9));

                DisabledSubscriber noam = new DisabledSubscriber("Noam", "Levi", new DateTime(2000, 3, 15), true);

                library.AddSubscriber(owen);
                library.AddSubscriber(dana);
                library.AddSubscriber(noam);

                Console.WriteLine("The loan period of a basic subscriber is " + owen.LoanPeriod + " days");
                Console.WriteLine("The loan period of a student subscriber is " + dana.LoanPeriod + " days");
                Console.WriteLine("The loan period of a disabled subscriber is " + noam.LoanPeriod + " days");

                Console.WriteLine();

                library.BorrowBook(twoCats, owen);
                library.BorrowBook(frogyBob, dana);
                library.BorrowBook(deepOceans, noam);

                Console.WriteLine("The basic subscriber has to return the book until " + owen.WhenBookHasToBeReturned(twoCats).ToString("d"));
                Console.WriteLine("The student subscriber has to return the book until " + dana.WhenBookHasToBeReturned(frogyBob).ToString("d"));
                Console.WriteLine("The disabled subscriber has to return the book until " + noam.WhenBookHasToBeReturned(deepOceans).ToString("d"));

                Console.WriteLine();

                library.ReturnBook(twoCats, new DateTime(2027, 6, 1), owen);
                library.ReturnBook(frogyBob, new DateTime(2027, 6, 1), dana);
                library.ReturnBook(deepOceans, new DateTime(2027, 6, 1), noam);

                Console.WriteLine("The fine of the basic subscriber after a late return is " + owen.AmountOfFines);
                Console.WriteLine("The fine of the student subscriber after a late return is " + dana.AmountOfFines);
                Console.WriteLine("The fine of the disabled subscriber after a late return is " + noam.AmountOfFines);

                Console.WriteLine();

                noam.IsHeHasAnIntellectualDisability = false;

                Console.WriteLine("After updating the disability mark, the loan period of the disabled subscriber is " + noam.LoanPeriod + " days");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}