using System;
using System.Collections.Generic;

namespace Project4
{
    internal static class Program
    {
        static void Main()
        {
            Animal dog = new Dog(4, 13, true, "Husky");
            Animal cat = new Cat(4, 18, true, false);
            Animal cat2 = new Cat(4, 17, true, true);

            Console.WriteLine(cat.Equals(dog));

            Animal[] arrayAnimals = new Animal[] { dog, cat, cat2 };

            foreach (Animal animal in arrayAnimals)
            {
                Console.WriteLine(animal.MakeSound());
            }

            List<Animal> listAnimals = new List<Animal> { dog, cat, cat2 };

            Dictionary<int, Animal> dictionatyAnimals = new Dictionary<int, Animal>
            {
                [1] = dog,
                [2] = cat,
                [3] = cat2
            };

        }
    }
}