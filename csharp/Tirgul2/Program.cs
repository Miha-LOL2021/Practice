using System;

namespace Name
{
    class Program
    {
        static void Main(string[] args)
        {
            SmartRefrigerator smartRefrigerator = new SmartRefrigerator();

            Item banana = new Item("Banana", "food", 14);
            Item milk = new Item("milk", "drink", 14);
            Item bread = new Item("bread", "food", 14);

            Dictionary<Item, int> buyList = new Dictionary<Item, int>{{banana, 5}, {milk, 1}, {bread, 1}};

            smartRefrigerator.AutoBuyList(buyList);
        }
    }
}