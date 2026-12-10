using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
internal class Program
{
    static void Main(string[] args)
    {
        bool isPrinted = false;
        while(!isPrinted)
        {
            Console.Clear();
            System.Console.WriteLine("Enter your number to know all the Fibonnachi digits before your number");

            if (int.TryParse(System.Console.ReadLine(), out int usNum))
            {
                if (usNum == 0)
                {
                    Console.WriteLine(0);
                    isPrinted = true;
                }
                else
                {
                    Console.Clear();
                    foreach (int i in Fibonnachi(usNum))
                    {
                        System.Console.Write(i + ", ");
                    }
                    isPrinted = true;
                }
            }
            else
            {
                Console.Clear();
                System.Console.WriteLine("Please enter a number. To try again press any button");
                Console.ReadKey();
            }
        } 
    }
    public static List<int> Fibonnachi(int usNum)
    {
        int counter = 2;
        int num1 = 0;
        int num2 = 1;

        var list = new List<int>();
        list.Add(0);
        list.Add(1);

        while (num2 < usNum && usNum >= num1 + num2)
        {
            list.Add(num1 + num2);
            num1 = num2;
            num2 = list[counter];
            counter++;
        }

        return list;
    }
}