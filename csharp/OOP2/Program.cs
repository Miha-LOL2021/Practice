using System;

namespace OOP2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Address alexAddress = new Address("Canada", "Toronto", 18);
                Address noamAddess = new Address("US", "New York", 4, 6, 7);

                Client alex = new Client("Alex", "Grant", alexAddress);
                Client noam = new Client("Noam", "Cole", noamAddess);

                alex = Member.UpgradeToMember(alex);
                noam = VIPMember.UpgradeToVIPMember(noam);

                Product KinderJoy = new Product("Kinder Joy", "Kinder", 15, 2.5);

                Parcel parcel = new Parcel(KinderJoy, noam, alex);

                Console.WriteLine(alexAddress);
                Console.WriteLine();
                Console.WriteLine(noamAddess);
                Console.WriteLine();
                Console.WriteLine(alex);
                Console.WriteLine();
                Console.WriteLine(noam);
                Console.WriteLine();
                Console.WriteLine(nameof(alex) + " is a " + alex.GetType().Name);
                Console.WriteLine();
                Console.WriteLine(nameof(noam) + " is a " + noam.GetType().Name);
                Console.WriteLine();
                Console.WriteLine(KinderJoy);
                Console.WriteLine();
                Console.WriteLine(parcel);
                Console.WriteLine();
                Console.WriteLine("Price of the parcel is $" + parcel.GetPrice());

                Product PC = new Product("PC", "ACER", 100, 2500);

                Parcel parcel2 = new Parcel(PC, noam, alex);

                Console.WriteLine(PC);
                Console.WriteLine();
                Console.WriteLine(parcel2);
                Console.WriteLine();
                Console.WriteLine("Price of the parcel is $" + parcel2.GetPrice());

                Parcel parcel3 = new Parcel(KinderJoy, noam, alex);

                Console.WriteLine();
                Console.WriteLine(KinderJoy);
                Console.WriteLine();
                Console.WriteLine(parcel3);
                Console.WriteLine();
                Console.WriteLine("Price of the parcel is $" + parcel3.GetPrice());

                RegularDelivery delivery = new RegularDelivery(parcel);
                FastDelivery delivery2 = new FastDelivery(parcel);

                Console.WriteLine();
                Console.WriteLine("Delivary will take " + delivery.GetEstimatedDays() + " day(s)");
                Console.WriteLine();
                Console.WriteLine("Delivary will take " + delivery2.GetEstimatedDays() + " day(s)");
                Console.WriteLine();
                Console.WriteLine("Price of the delivery is $" + delivery.GetPrice());
                Console.WriteLine();
                Console.WriteLine("Price of the delivery is $" + delivery2.GetPrice());

                DeliveryCenter deliveryCenter = new DeliveryCenter("Delivery center name of Bob");


                Console.WriteLine();
                Console.WriteLine(deliveryCenter);

                deliveryCenter.AddParcel(parcel);
                deliveryCenter.AddParcel(parcel2);
                deliveryCenter.AddParcel(parcel3);

                Console.WriteLine();
                Console.WriteLine(deliveryCenter.GetInfo());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
