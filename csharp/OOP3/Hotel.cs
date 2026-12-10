using System;
using System.Collections.Generic;

namespace OOP3
{
    internal class Hotel
    {
        private const int MIN_VALUE = 1;
        private const int MAX_ROOM_RATING = 3;

        public string Name { get; }
        private Dictionary<int, Room> _roomDictionary;

        public IReadOnlyCollection<Room> Rooms => _roomDictionary.Values;

        public Hotel(string name)
        {
            ErrorCheck.EmptyCheck(name, nameof(name));

            Name = name;

            _roomDictionary = new Dictionary<int, Room>();
        }

        public void AddRoom(Room room)
        {
            ErrorCheck.NullCheck(room, nameof(room));

            _roomDictionary.Add(room.RoomNumber, room);
        }

        public void CheckIn(int roomRating, Guest guest)
        {
            ErrorCheck.NullCheck(guest, nameof(guest));

            CheckIn(roomRating, [guest]);
        }

        public void CheckIn(int roomRating, params Guest[] guests)
        {
            ErrorCheck.NullCheck(guests, nameof(guests));

            ErrorCheck.SmallerCheck(roomRating, MIN_VALUE, nameof(roomRating));
            ErrorCheck.BiggerCheck(roomRating, MAX_ROOM_RATING, nameof(roomRating));

            if (_roomDictionary.Count == 0)
                throw new InvalidOperationException("The hotel does not have any room, is still building");

            Room room = FindRoomByRating(roomRating);

            room.AddGuests(guests);
        }

        public decimal CheckOut(string FullName, double guestSatisfactionRating)
        {
            ErrorCheck.EmptyCheck(FullName, nameof(FullName));

            if (_roomDictionary.Count == 0)
                throw new InvalidOperationException("The hotel does not have any room, is still building");

            foreach (Room room in _roomDictionary.Values)
            {
                if (room.GuestsDictionary.ContainsKey(FullName))
                {
                    decimal price = CalculatingThePrice(room);

                    room.RemoveGuests(guestSatisfactionRating);

                    return price;
                }
            }

            throw new InvalidOperationException("There is no guest with a name " + FullName);
        }

        public void Upgrade(string FullName)
        {
            ErrorCheck.EmptyCheck(FullName, nameof(FullName));

            Room room = null;
            Room roomBest = null;

            foreach (Room r in _roomDictionary.Values)
            {
                if (r.GuestsDictionary.ContainsKey(FullName))
                {
                    room = r;
                    roomBest = FindRoomByRating(r.RoomRating + 1);

                    break;
                }
            }

            if (room == null)
                throw new InvalidOperationException("There is no guest with a name " + FullName);

            room.SwitchingRoom(roomBest);
        }

        private Room FindRoomByRating(int roomRating)
        {
            ErrorCheck.BiggerCheck(roomRating, MAX_ROOM_RATING, nameof(roomRating));

            Room MatchingRoom = null;

            foreach (Room room in _roomDictionary.Values)
            {
                if (room.RoomRating == roomRating)
                {
                    if (!room.IsRoomTaken())
                    {
                        MatchingRoom = room;

                        break;
                    }
                }
            }

            if (MatchingRoom == null)
                throw new InvalidOperationException("The hotel has no available rooms with rating " + roomRating);

            return MatchingRoom;
        }

        private decimal CalculatingThePrice(Room room)
        {
            decimal totalPrice = (room.RoomRating * 100 + room.CleanRating * 50)
                * room.GuestsDictionary.Count * room.FloorNumber + room.MiniBar.TotalPrice;

            return totalPrice;
        }

        public override string ToString()
        {
            return "Name:" + Name;
        }

        public override bool Equals(object obj)
        {
            Hotel other = obj as Hotel;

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
