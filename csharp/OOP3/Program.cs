using System;
using System.Xml;

namespace OOP3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Vodka vodka = new Vodka();
                Wine wine = new Wine();
                Beer beer = new Beer();
                OrangeJuice orangeJuice = new OrangeJuice();
                Chips chips = new Chips();
                Nuts nuts = new Nuts();

                MiniBar miniBar = new MiniBar("Mini Bar", vodka, beer, nuts, orangeJuice);
                MiniBar miniBar2 = new MiniBar("Mini Bar", vodka, beer, nuts, beer, beer);

                miniBar.AddItem(chips, vodka);
                miniBar.AddItem(wine);

                foreach (Consumable consumable in miniBar.ConsumableList)
                {
                    Console.WriteLine(consumable + "\n");
                }

                Console.WriteLine();
                Console.WriteLine();

                miniBar.TakeItem(vodka, beer);
                miniBar.TakeItem(vodka);

                foreach (Consumable consumable in miniBar.ConsumableList)
                {
                    Console.WriteLine(consumable + "\n");
                }

                Console.WriteLine(miniBar.TotalPrice);

                Console.WriteLine();
                Console.WriteLine();

                Room room = new Room(miniBar, 67, 1, 8);
                Room room2 = new Room(miniBar2, 169, 2, 10);

                Guest alex = new Guest("Alex", "Ray", new DateTime(2005, 7, 14));

                Console.WriteLine(room);
                Console.WriteLine();
                Console.WriteLine(room2);
                Console.WriteLine();
                Console.WriteLine(alex);
                Console.WriteLine();
                Console.WriteLine();

                Hotel hotel = new Hotel("hotel name of Noam");

                hotel.AddRoom(room);
                hotel.AddRoom(room2);

                foreach (Room r in hotel.Rooms)
                {
                    Console.WriteLine(r + "\n");
                }

                hotel.CheckIn(1, alex);

                foreach (Room r in hotel.Rooms)
                {
                    Console.WriteLine(r + "\n");
                }

                hotel.Upgrade(alex.FullName);

                Console.WriteLine(room2);
                Console.WriteLine();
                Console.WriteLine();

                decimal price = hotel.CheckOut(alex.FullName, 5.0);

                Console.WriteLine("Price:" + price);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
