using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;

namespace OOP6 
{
    internal sealed class Importor
    {
        private Dictionary<string, Car> _cars = new Dictionary<string, Car>();

        public IReadOnlyCollection<Car> Cars => _cars.Values;

        public void AddCar(Car car)
        {
            ErrorCheck.NullCheck(car, nameof(car));

            if (_cars.ContainsKey(car.Id))
                throw new InvalidOperationException("This car already in the list");

            _cars.Add(car.Id, car);
        }

        public void RemoveCar(string id)
        {
            ErrorCheck.EmptyCheck(id, nameof(id));

            if (!_cars.ContainsKey(id))
                throw new InvalidOperationException("This car is not list");

            _cars.Remove(id);
        }

        public List<Car> FindCarsWithEquipment(List<string> neededEquipments)
        {
            ErrorCheck.NullCheck(neededEquipments, nameof(neededEquipments));

            foreach (string neededEquipment in neededEquipments)
            {
                ErrorCheck.EmptyCheck(neededEquipment, nameof(neededEquipment));
            }

            List <Car> matchingCars = new List<Car>();

            foreach (Car car in _cars.Values)
            {
                bool hasAllEquipments = true;

                foreach (string needed in neededEquipments)
                {
                    if (!car.Equipments.Contains(needed))
                    {
                        hasAllEquipments = false;
                        break;
                    }
                }

                if (hasAllEquipments)
                    matchingCars.Add(car);
            }

            return matchingCars;
        }

        public List<Car> CarsThatNotReady()
        {
            List<Car> carsThatNotReady = new List<Car>();

            foreach (Car car in _cars.Values)
            {
                if (!car.IsReady || !car.IsFree)
                    carsThatNotReady.Add(car);
            }

            return carsThatNotReady;
        }

        public List<Car> CarsThatReady()
        {
            List<Car> carsThatReady = new List<Car>();

            foreach (Car car in _cars.Values)
            {
                if (car.IsReady && car.IsFree)
                    carsThatReady.Add(car);
            }

            return carsThatReady;
        }

        public List<Car> CarsThatNeedToBeWashedToday()
        {
            List<Car> carsThatNeedToBeWashedToday = new List<Car>();

            foreach (Car car in _cars.Values)
            {
                if (!car.IsReady && !car.IsFree)
                    carsThatNeedToBeWashedToday.Add(car);
            }

            return carsThatNeedToBeWashedToday;
        }

        public void MarkAsOrderedCar(Car car)
        {
            ErrorCheck.NullCheck(car, nameof(car));

            car.MarkAsOrderedCar();
        }
        public void RemoveMarkOrderedCar(Car car)
        {
            ErrorCheck.NullCheck(car, nameof(car));

            car.RemoveMarkOrderedCar();
        }

        public void MarkAsNeedToWashImmediately(Car car)
        {
            ErrorCheck.NullCheck(car, nameof(car));

            car.MarkAsNeedToWashImmediately();
        }

        public void RemoveMarkNeedToWashImmediately(Car car)
        {
            ErrorCheck.NullCheck(car, nameof(car));

            car.RemoveMarkNeedToWashImmediately();
        }
    }
}
