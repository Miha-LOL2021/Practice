using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Program1
{
    internal class Program1
    {
        private static void Main(string[] args)
        {
            Animal Dog = new Animal("Dog", 3, 4, true);
            
            System.Console.WriteLine(Dog);
        } 
    }

    class Animal
    {
        public static int Counter { get; private set; } = 0;
        public string Name {get; set;}
        public int Age {get; set;}
        public int LegCount {get; set;}
        public bool IfYonek {get; set;}

        public virtual void MakeSound()
        {
            System.Console.WriteLine("Animal Sound!");
        }

        public Animal(string Name, int Age, int LegCount, bool IfYonek)
        {
            this.Name = Name;
            this.Age = Age;
            this.LegCount = LegCount;
            this.IfYonek = IfYonek;

            Counter++;
        }

        public override bool Equals(object? obj)
        {
            if(obj is Animal)
            {
                Animal other = (Animal)obj;
                return this.Name == other.Name && this.Age == other.Age && this.LegCount == other.LegCount && this.IfYonek == other.IfYonek;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Age, LegCount, IfYonek);
        }

        public override string ToString()
        {
            return $"Name {Name}, age {Age}, leg count {LegCount}, if yonek {IfYonek}";
        }
    }

    class Cat : Animal
    {
        public Cat (string Name, int Age, int LegCount, bool IfYonek) : base(Name, Age, LegCount, IfYonek)
        {
            
        }

        public override void MakeSound()
        {
            System.Console.WriteLine("Meow!");
        }
    }

    class Dog : Animal
    {
        public Dog (string Name, int Age, int LegCount, bool IfYonek, string Color) : base(Name, Age, LegCount, IfYonek)
        {
            
        } 

        public override void MakeSound()
        {
            System.Console.WriteLine("Bark!");
        }

        enum Color
        {
            White, Black, Brown
        }
    }
    
    interface Imenu
    {
        public void MakePasta();
        public void Makelazania();
    }

    class Menu : Imenu
    {
        public void MakePasta()
        {
            System.Console.WriteLine("Making Pasta");
        }

        public void Makelazania()
        {
            System.Console.WriteLine("Making lazania");
        }
    }
}