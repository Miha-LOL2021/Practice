namespace OOP5
{
    internal class Song
    {
        private const int MAX_LENGTH_IN_SECOND = 3600;
        private const int MIN_LENGTH_IN_SECOND = 0;

        public Category Category { get; set; }
        public string Name { get; }
        public Creator Creator { get; }
        public int LengthInSecond { get; }

        public Song(string name, Creator creator, int lengthInSecond, Category category)
        {
            ErrorCheck.SmallerCheck(lengthInSecond, MIN_LENGTH_IN_SECOND, nameof(lengthInSecond));
            ErrorCheck.BiggerCheck(lengthInSecond, MAX_LENGTH_IN_SECOND, nameof(lengthInSecond));

            Name = ErrorCheck.EmptyCheck(name, nameof(name));
            Creator = ErrorCheck.NullCheck(creator, nameof(creator));
            LengthInSecond = lengthInSecond;
            Category = category;
        }

        public override string ToString() => $"Name:{Name}, Creator:{Creator}, Length:{LengthInSecond / 60}:{LengthInSecond % 60}";

        public override bool Equals(object obj) => obj is Song song && Name == song.Name && Creator.Equals(song.Creator) && LengthInSecond == song.LengthInSecond;

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Name.GetHashCode();
            hash = hash * 31 + Creator.GetHashCode();
            hash = hash * 31 + LengthInSecond.GetHashCode();
            return hash;
        }
    }
}
