using System;
using System.Collections.Generic;
using System.Text;
namespace MovieShop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var shrek = new Movie("Shrek", 2001, "Michel", GenreEnum.Comedy, "Shrek, Fiona, Donkey");
            var shrek2 = new Movie("Shrek2", 2009, "Michel", GenreEnum.Comedy, "Shrek, Fiona, Donkey");

            var sherkDVD = new PhysicalMovie(shrek, TypeEnum.DVD, 2m);
            var sherk2DVD = new PhysicalMovie(shrek2, TypeEnum.DVD, 2m);

            var yuval = new Client("Yuval", "Katzh");
            var david = new Client("David", "Moshe");

            var banShop = new MovieShop("Ban shop");

            string msg;

            msg = banShop.AddMovieToList(sherkDVD);
            Console.WriteLine(msg);
            msg = banShop.AddMovieToList(sherk2DVD);
            Console.WriteLine(msg);

            msg = yuval.AddToBalance(100m);
            Console.WriteLine(msg);
            msg = david.AddToBalance(100m);
            Console.WriteLine(msg);

            msg = banShop.BorrowMovie(sherkDVD, new DateOnly(2026, 10, 10), yuval);
            Console.WriteLine(msg);
            msg = banShop.BorrowMovie(sherk2DVD, new DateOnly(2026, 10, 10), david);
            Console.WriteLine(msg);

            msg = banShop.ReturnMovie(sherkDVD, new DateOnly(2026, 10, 12), yuval);
            Console.WriteLine(msg);
            msg = banShop.ReturnMovie(sherk2DVD, new DateOnly(2026, 10, 14), david);
            Console.WriteLine(msg);
        }
    }
}