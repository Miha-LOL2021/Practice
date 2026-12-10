using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;

namespace OOP6
{
    internal abstract class Car
    {
        private const int DAYS_TO_NEXT_CLEANING = 30;
        private const int MAX_COUNT_OF_ID = 100000000;
        private const int ID_LENGTH = 8;

        private List<string> _equipments = new List<string>();
        private static HashSet<string> _hashSet = new HashSet<string>();
        private static Random _random = new Random();

        protected abstract string CarTypeLabel { get; }
        public Color Color { get; }
        public string MakerCompany { get; }
        public string Model { get; }
        public DateTime MakeDate { get; }
        public TypeOfEngine TypeOfEngine { get; }
        public int HorsePower { get; }
        public IReadOnlyList<string> Equipments => _equipments;
        public string Id { get; }
        public DateTime CleaningDate { get; private set; }
        public bool IsNeedToWashImmediately { get; private set; } = false;
        public bool IsFree { get; private set; } = true;
        public bool IsReady => CleaningDate > DateTime.Now && !IsNeedToWashImmediately;

        protected Car(List<string> equipments, Color color, string makerCompany, string model, DateTime makeDate, TypeOfEngine typeOfEngine, int horsePower)
        {
            ErrorCheck.NullCheck(equipments, nameof(equipments));

            foreach (string equipment in equipments)
            {
                ErrorCheck.EmptyCheck(equipment, nameof(equipment));
            }

            foreach (string equipment in equipments)
            {
                _equipments.Add(equipment.Trim());
            }

            Color = color;
            MakerCompany = ErrorCheck.EmptyCheck(makerCompany, nameof(makerCompany)); ;
            Model = ErrorCheck.EmptyCheck(model, nameof(model));
            MakeDate = ErrorCheck.DateCheck(makeDate, nameof(makeDate));
            TypeOfEngine = typeOfEngine;
            HorsePower = ErrorCheck.NegativeCheck(horsePower, nameof(horsePower));
            CleaningDate = DateTime.Now.AddDays(DAYS_TO_NEXT_CLEANING);

            string id = null;

            for (int i = 100; i > 0; i--)
            {
                id = _random.Next(MAX_COUNT_OF_ID).ToString("d" + ID_LENGTH);

                if (_hashSet.Add(id))
                {
                    Id = id;

                    break;
                }
            }

            if (Id == null)
                throw new ArgumentException($"All {nameof(Id)} already taken", nameof(Id));
        }

        public void MoveCleaningDate()
        {
            CleaningDate = CleaningDate.AddDays(DAYS_TO_NEXT_CLEANING);
        }

        public void MarkAsNeedToWashImmediately()
        {
            IsNeedToWashImmediately = true;
        }

        public void RemoveMarkNeedToWashImmediately()
        {
            IsNeedToWashImmediately = false;
        }

        public void MarkAsOrderedCar()
        {
            IsFree = false;
        }
        public void RemoveMarkOrderedCar()
        {
            IsFree = true;
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Car other = (Car)obj;

            return Color == other.Color &&
                   MakerCompany == other.MakerCompany &&
                   Model == other.Model &&
                   MakeDate == other.MakeDate &&
                   TypeOfEngine == other.TypeOfEngine &&
                   HorsePower == other.HorsePower;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Color, MakerCompany, Model, MakeDate, TypeOfEngine, HorsePower);
        }

        public override string ToString()
        {
            return $"{MakerCompany}, {Model}, {CarTypeLabel}, {TypeOfEngine} Engine, {HorsePower} hp, {CleaningDate.ToString("d.M.yyyy")}";
        }
    }
}
