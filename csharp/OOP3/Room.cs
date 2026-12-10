using System;
using System.Collections.Generic;

namespace OOP3
{
    internal class Room
    {
        private const int MAX_ROOM_NUMBER = 500;
        private const int MAX_ROOM_RATING = 3;
        private const int MAX_CLEAN_RATING = 10;
        private const double MAX_GUEST_SATISFACTION_RATING = 5.0;
        private const int MIN_VALUE = 1;

        private Dictionary<string, Guest> _guestsDictionary;

        public MiniBar MiniBar { get; }
        public int FloorNumber { get; }
        public int RoomNumber { get; }
        public IReadOnlyDictionary<string, Guest> GuestsDictionary => _guestsDictionary;
        public int RoomRating { get; }
        public int CleanRating { get; }
        public double GuestSatisfactionRating { get; private set; }

        public Room(MiniBar miniBar, int roomNumber, int roomRating, int cleanRating)
        {
            ErrorCheck.NullCheck(miniBar, nameof(miniBar));

            ErrorCheck.SmallerCheck(roomNumber, MIN_VALUE, nameof(roomNumber));
            ErrorCheck.BiggerCheck(roomNumber, MAX_ROOM_NUMBER, nameof(roomNumber));

            ErrorCheck.SmallerCheck(roomRating, MIN_VALUE, nameof(roomRating));
            ErrorCheck.BiggerCheck(roomRating, MAX_ROOM_RATING, nameof(roomRating));

            ErrorCheck.SmallerCheck(cleanRating, MIN_VALUE, nameof(cleanRating));
            ErrorCheck.BiggerCheck(cleanRating, MAX_CLEAN_RATING, nameof(cleanRating));

            _guestsDictionary = new Dictionary<string, Guest>();

            int floor = roomNumber;
            while (floor >= 10)
            {
                floor /= 10;
            }

            MiniBar = miniBar;
            FloorNumber = floor;
            RoomNumber = roomNumber;
            RoomRating = roomRating;
            CleanRating = cleanRating;
            GuestSatisfactionRating = 1.0;
        }

        public bool IsRoomTaken()
        {
            if (_guestsDictionary.Count == 0)
                return false;

            return true;
        }

        public static Room RoomRatingCheck(Room room1, Room room2)
        {
            if (room1.RoomRating > room2.RoomRating)
                return room1;

            return room2;
        }

        public void AddGuests(params Guest[] guests) => AddGuests((IEnumerable<Guest>)guests);

        public void AddGuests(IEnumerable<Guest> source)
        {
            ErrorCheck.NullCheck(source, nameof(source));

            if (IsRoomTaken())
                throw new InvalidOperationException("Room is already taken");
        
            foreach (Guest item in source)
            {
                ErrorCheck.NullCheck(item, nameof(item));

                if (_guestsDictionary.ContainsKey(item.FullName))
                    throw new InvalidOperationException("Guest already in the room");

                _guestsDictionary.Add(item.FullName, item);

                GuestSatisfactionRating = 1.0;
            }
        }

        public void SwitchingRoom(Room room)
        {
            ErrorCheck.NullCheck(room, nameof(room));
            
            room.AddGuests(_guestsDictionary.Values);
            
            _guestsDictionary.Clear();
        }

        public void RemoveGuests(double guestSatisfactionRating)
        {
            ErrorCheck.SmallerCheck(guestSatisfactionRating, MIN_VALUE, nameof(guestSatisfactionRating));
            ErrorCheck.BiggerCheck(guestSatisfactionRating, MAX_GUEST_SATISFACTION_RATING, nameof(guestSatisfactionRating));

            GuestSatisfactionRating = guestSatisfactionRating;

            _guestsDictionary.Clear();
        }

        public override string ToString()
        {
            return $"Mini bar:({MiniBar}), Floor number:{FloorNumber}, Room number:{RoomNumber}, " +
                $"Room rating:{RoomRating}, Clean rating:{CleanRating}, Guest satisfaction rating:{GuestSatisfactionRating}";
        }

        public override bool Equals(object obj)
        {
            Room other = obj as Room;

            if (other == null)
                return false;

            return RoomNumber == other.RoomNumber;
        }

        public override int GetHashCode()
        {
            return RoomNumber;
        }
    }
}
