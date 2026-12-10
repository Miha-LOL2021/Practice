namespace Name
{
    class SmartRefrigerator
    {
        private Dictionary<Item, int> items= new Dictionary<Item, int>{};

        public void AddItem(Item item)
        {
            if (items.ContainsKey(item))
            {
                items[item]++;
            }
            else
            {
                items[item] = 1;
            }

            Console.WriteLine("The item has been added successfully");
        }

        public void TakenItem(Item item)
        {
           if (items.ContainsKey(item) && items[item] > 0)
            {
                items[item]--;
                Console.WriteLine("The item has been taken successfully");
            }
            else
            {
                Console.WriteLine("There are not enough items to issue items to the user");
            }
        }

        public void AutoBuyList(Dictionary<Item, int> buyList)
        {
            foreach (var item in buyList)
            {
                System.Console.WriteLine(item);
            }
        }

        public void ShowItems()
        {
            foreach (var item in items)
            {
                System.Console.WriteLine(item);
            }
        }

         public override string ToString()
        {
            return $"Item list: {items.Count}";
        }

        public override bool Equals(object? obj)
        {
            if(obj is SmartRefrigerator)
            {
                SmartRefrigerator other = (SmartRefrigerator) obj;
                return this.items == other.items;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(items);
        }
    }
}