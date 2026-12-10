using System;
using System.Collections.Generic;

namespace OOP3
{
    internal class MiniBar
    {
        private List<Consumable> _consumableList;

        public decimal TotalPrice { get; private set; } = 0;
        public string Name { get; }

        public IReadOnlyList<Consumable> ConsumableList => _consumableList;

        public MiniBar(string name) 
        {
            ErrorCheck.EmptyCheck(name, nameof(name));

            _consumableList = new List<Consumable>();

            Name = name;
        }

        public MiniBar(string name, params Consumable[] сonsumables)
        {
            ErrorCheck.EmptyCheck(name, nameof(name));

            _consumableList = new List<Consumable>();

            AddItem(сonsumables);

            Name = name;
        }

        public void AddItem(Consumable consumable) => AddItem([consumable]);

        public void AddItem(params Consumable[] consumables)
        {
            ErrorCheck.NullCheck(consumables, nameof(consumables));

            foreach (Consumable item in consumables)
            {
                ErrorCheck.NullCheck(item, nameof(item));

                _consumableList.Add(item);
            }
        }

        public void TakeItem(Consumable consumable) => TakeItem([consumable]);

        public void TakeItem(params Consumable[] consumables)
        {
            ErrorCheck.NullCheck(consumables, nameof(consumables));

            foreach (Consumable item in consumables)
            {
                ErrorCheck.NullCheck(item, nameof(item));

                if (!_consumableList.Contains(item))
                    throw new InvalidOperationException("Mini bar does not contains " + item.Name);

                _consumableList.Remove(item);

                TotalPrice += item.Price;
            }
        }

        public override string ToString()
        {
            return "Name:" + Name;
        }

        public override bool Equals(object obj)
        {
            MiniBar other = obj as MiniBar;

            if (other == null)
                return false;

            return Name == other.Name;
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }
    }
}
