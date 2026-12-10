using System.Collections.Generic;

namespace OOP5
{
    internal sealed class Albom
    {
        private List<Song> _songs;

        public string Name { get; }
        public IReadOnlyList<Song> Songs => _songs;

        public Albom(string name, params Song[] songs)
        {
            Name = ErrorCheck.EmptyCheck(name, nameof(name));

            ErrorCheck.NullCheck(songs, nameof(songs));

            foreach (Song song in songs)
            {
                ErrorCheck.NullCheck(song, nameof(song));
            }

            _songs = new List<Song>(songs);
        }

        public override string ToString()
        {
            return $"Name:{Name}";
        }

        public override bool Equals(object obj)
        {
            Albom other = obj as Albom;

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
