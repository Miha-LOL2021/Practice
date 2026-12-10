using System;

namespace Name
{
    class Program
    {
        static void Main(string[] args)
        {
            BankAccount user = new BankAccount("Alex");
            BankAccount user2 = new BankAccount("Noam");

            user.addORsubtractMoneyFromBalance(-100);
            user.addORsubtractMoneyFromBalance(100);
            System.Console.WriteLine(user);
        }
    }
}