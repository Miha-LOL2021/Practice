using System.Collections.Generic;

namespace OOP4
{
    internal sealed class Connection
    {
        private const int ID_LENGTH = 6;

        private static Dictionary<string, Connection> _connectionsDictionary = new Dictionary<string, Connection>();

        public string Id { get; }
        public User User1 { get; }
        public User User2 { get; }

        public static IReadOnlyCollection<Connection> Connections => _connectionsDictionary.Values;

        public Connection(User user1, User user2)
        {
            ErrorCheck.NullCheck(user1, nameof(user1));
            ErrorCheck.NullCheck(user2, nameof(user2));

            Id id = new Id("abcdefghijklmnopqrstuvwxyz0123456789", ID_LENGTH);

            User1 = user1; 
            User2 = user2; 
            Id = id.Value;

            _connectionsDictionary.Add(Id, this);
        }

        public void RemoveConnection()
        {
            _connectionsDictionary.Remove(Id);
        }

        public override string ToString()
        {
            return $"Id:{Id}, User1:{User1.FullName}, User2:{User2.FullName}";
        }

        public override bool Equals(object obj)
        {
            Connection other = obj as Connection;

            if (other == null)
                return false;

            return Id == other.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
