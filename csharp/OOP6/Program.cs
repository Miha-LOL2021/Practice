using System;
using System.Collections.Generic;

namespace OOP6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Try("Create car with empty model", () => new ShowCar(new List<string>() { "Engine", "Doors" }, Color.Black, "Tesla", "     ",
                new DateTime(2020, 5, 2), TypeOfEngine.Electric, 81, DateTime.Now, 50));

            Try("Create car with null equipments", () => new ShowCar(new List<string>() { null, null }, Color.Black, "Tesla", "Model 3",
                new DateTime(2020, 5, 2), TypeOfEngine.Electric, 81, DateTime.Now, 50));

            Try("Create car with negative km", () => new ShowCar(new List<string>() { "Engine", "Doors" }, Color.Black, "Tesla", "Model 3",
                new DateTime(2020, 5, 2), TypeOfEngine.Electric, 81, DateTime.Now, -50));

            Try("Create car with negative price", () => new SoldCar(new List<string>() { "Engine", "Doors", "Windows" }, Color.White, "Ford", "Octavia",
                new DateTime(2018, 3, 5), TypeOfEngine.Petrol, 121, "Alex", -100000, "Noam"));

            SoldCar ford = new SoldCar(new List<string>() { "Engine", "Doors", "Windows" }, Color.White, "Ford", "Focus",
                new DateTime(2018, 3, 5), TypeOfEngine.Petrol, 121, "Alex", 100000, "Noam");

            ShowCar tesla = new ShowCar(new List<string>() { "Engine", "Doors" }, Color.Black, "Tesla", "Model 3",
                new DateTime(2023, 6, 1), TypeOfEngine.Electric, 81, DateTime.Now, 50);

            ShowCar skoda = new ShowCar(new List<string>() { "Engine" }, Color.Black, "Skoda", "Octavia",
                new DateTime(2020, 5, 2), TypeOfEngine.Hybrid, 63, DateTime.Now, 23);

            Console.WriteLine();
            Console.WriteLine(ford);
            Console.WriteLine();
            Console.WriteLine(tesla);
            Console.WriteLine();
            Console.WriteLine(skoda);
            Console.WriteLine();

            Importor importor = new Importor();

            Try("Add null car", () => new Importor().AddCar(null));

            Try("Remove car that not in the list", () => new Importor().RemoveCar(ford.Id));

            importor.AddCar(ford);
            importor.AddCar(tesla);
            importor.AddCar(skoda);

            Try("Add the same car twice", () =>
            {
                Importor importor = new Importor();
                importor.AddCar(ford);
                importor.AddCar(ford);
            });

            foreach (Car car in importor.Cars)
            {
                Console.WriteLine(car + "\n");
            }

            Try("Remove car by not real id", () => new Importor().RemoveCar(""));

            importor.RemoveCar(ford.Id);

            foreach (Car car in importor.Cars)
            {
                Console.WriteLine(car + "\n");
            }

            Console.WriteLine();

            ShowCar bmw = new ShowCar(new List<string>() { "Engine" }, Color.Grey, "BMW", "M80",
                new DateTime(2020, 5, 2), TypeOfEngine.Petrol, 42, DateTime.Now, 87);

            importor.AddCar(bmw);

            foreach (Car car in importor.Cars)
            {
                Console.WriteLine(car + "\n");
            }

            Console.WriteLine();
            Console.WriteLine();

            foreach (Car car in importor.FindCarsWithEquipment(new List<string>() { "Engine", "Doors" }))
            {
                Console.WriteLine(car + "\n");
            }

            bmw.MoveCleaningDate();

            Console.WriteLine(bmw);
            Console.WriteLine();
            Console.WriteLine();

            importor.MarkAsNeedToWashImmediately(bmw);

            Console.WriteLine("Car that not ready:");

            foreach (Car car in importor.CarsThatNotReady())
            {
                Console.WriteLine(car + "\n");
            }

            importor.MarkAsOrderedCar(tesla);
            importor.MarkAsNeedToWashImmediately(tesla);


            Console.WriteLine("Car that ready:");

            foreach (Car car in importor.CarsThatReady())
            {
                Console.WriteLine(car + "\n");
            }

            Console.WriteLine("Cars that need to be washed today:");

            foreach (Car car in importor.CarsThatNeedToBeWashedToday())
            {
                Console.WriteLine(car + "\n");
            }
        }

        public static void Try(string title, Action action)
        {
            try
            {
                Console.WriteLine($"=== {title} ===");
                action();
                Console.WriteLine("NO ERROR!!!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Excepcted: " + ex.GetType().Name + ": " + ex.Message + "\n");
            }
        }
    }
}
