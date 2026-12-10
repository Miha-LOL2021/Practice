using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.Metrics;
using System.Linq;

namespace OOP5
{
    internal abstract class User : Person
    {
        public const string MAIL_END = "@mail.com";
        public const int MAX_PASSWORD_LENGTH = 16;

        private string _password;
        protected List<Song> _favoriteSongs;
        protected List<Song> _currentPlaylist;
        protected Stack<Song> _songsHistory;
        protected Stack<Albom> _albomHistory;
        protected static List<Song> _allSongInSystem = new List<Song>();

        protected int _indexCurrentSong = 0;
        public string Mail { get; }
        public Song CurrentSong { get; protected set; }
        public bool IsLogin { get; protected set; } = false;
        public bool IsPlaying { get; protected set; } = false;
        public IReadOnlyList<Song> FavoriteSongs => _favoriteSongs;
        public IReadOnlyList<Song> CurrentPlaylist => _currentPlaylist;
        public IReadOnlyCollection<Song> SongsHistory => _songsHistory; 
        public IReadOnlyCollection<Albom> AlbomHistory => _albomHistory; 

        public User(string name, string familyName, DateTime birthDate, string mail, string password) : base(name, familyName, birthDate)
        {
            ErrorCheck.EmptyCheck(password, nameof(password));
            ErrorCheck.BiggerCheck(password.Length, MAX_PASSWORD_LENGTH, nameof(password));


            Mail = ErrorCheck.MailCheck(mail, MAIL_END, nameof(mail));
            _password = password;



            _favoriteSongs = new List<Song>();
            _currentPlaylist = new List<Song>();
            _songsHistory = new Stack<Song>();
            _albomHistory = new Stack<Albom>();
        }

        protected virtual bool CanGoToPreviousSong => false;
        protected virtual bool CanManageSongs => false;
        protected virtual int HowManySongsCanUserAddToFavorite => 0;

        public void PreviousSong()
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            if (!CanGoToPreviousSong)
                throw new PermissionDeniedException(GetType().Name + " is not allowed to go to the previous song");

            if (CurrentSong == null)
                throw new SomeSongMustToBePlayedException("To do this some song must to be played");

            _indexCurrentSong--;

            if (_indexCurrentSong < 0)
                _indexCurrentSong = _currentPlaylist.Count - 1;

            Play();
        }

        public void AddSong(params Song[] songs)
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            if (!CanManageSongs)
                throw new PermissionDeniedException(GetType().Name + " is not allowed to add songs");

            ErrorCheck.NullCheck(songs, nameof(songs));

            List<Song> checkedSongs = new List<Song>();

            foreach (Song song in songs)
            {
                ErrorCheck.NullCheck(song, nameof(song));

                checkedSongs.Add(song);
            }

            _allSongInSystem.AddRange(checkedSongs);
        }

        public void DeleteSong(params Song[] songs)
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            if (!CanManageSongs)
                throw new PermissionDeniedException(GetType().Name + " is not allowed to delete songs");

            ErrorCheck.NullCheck(songs, nameof(songs));

            List<Song> checkedSongs = new List<Song>();

            foreach (Song song in songs)
            {
                ErrorCheck.NullCheck(song, nameof(song));

                checkedSongs.Add(song);
            }

            foreach (Song song in checkedSongs)
            {
                _allSongInSystem.Remove(song);
            }
        }


        public void AddToFavorite()
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            if (CurrentSong == null)
                throw new SomeSongMustToBePlayedException("To do this some song must to be played");

            if (_favoriteSongs.Count == HowManySongsCanUserAddToFavorite)
                throw new PermissionDeniedException(GetType().Name + $" is not allowed to add more than {HowManySongsCanUserAddToFavorite} songs to favorite");

            _favoriteSongs.Add(CurrentSong);
        }

        public void ChoosePlaylist(List<Song> playlist)
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            ErrorCheck.NullCheck(playlist, nameof(playlist));

            if (playlist.Count == 0)
                throw new ArgumentException(nameof(playlist) + " cannot be empty", nameof(playlist));

            List<Song> songs = new List<Song>();

            foreach (Song song in playlist)
            {
                ErrorCheck.NullCheck(song, nameof(song));

                songs.Add(song);
            }

            _currentPlaylist.Clear();

            _indexCurrentSong = 0;

            _currentPlaylist.AddRange(songs);
        }

        public void ChoosePlaylist(Albom albom)
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            ErrorCheck.NullCheck(albom, nameof(albom));

            if (albom.Songs.Count == 0)
                throw new ArgumentException(nameof(albom) + " cannot be empty", nameof(albom));

            List<Song> songs = new List<Song>();

            foreach (Song song in albom.Songs)
            {
                ErrorCheck.NullCheck(song, nameof(song));

                songs.Add(song);
            }

            _currentPlaylist.Clear();

            _indexCurrentSong = 0;

            _currentPlaylist.AddRange(songs);

            _albomHistory.Push(albom);
        }

        public void Play()
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            if (_currentPlaylist.Count == 0)
                throw new SomePlaylistMustToBeChosenException("Some playlist must to be chosen");

            IsPlaying = true;

            CurrentSong = _currentPlaylist[_indexCurrentSong];

            _songsHistory.Push(_currentPlaylist[_indexCurrentSong]);
        }

        public void Stop()
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            if (CurrentSong == null)
                throw new SomeSongMustToBePlayedException("To do this some song must to be played");

            IsPlaying = false;
        }

        public void NextSong()
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            if (CurrentSong == null)
                throw new SomeSongMustToBePlayedException("To do this some song must to be played");

            _indexCurrentSong++;

            if (_indexCurrentSong == _currentPlaylist.Count)
                _indexCurrentSong = 0;

            Play();
        }

        public void Login(string mail, string password)
        {

            ErrorCheck.EmptyCheck(mail, nameof(mail));
            ErrorCheck.EmptyCheck(password, nameof(password));

            if (mail != Mail || password != _password)
                throw new LoginFailedException("Mail or password don't match with the user mail and password");

            IsLogin = true;
        }

        public void Logout()
        {
            IsLogin = false; 
        }

        public void ShowHistory()
        {
            if (!IsLogin)
                throw new InvalidOperationException("To do this you must to be login");

            if (_songsHistory.Count == 0)
            {
                Console.WriteLine("Your lisen history is empty");
                return;
            }

            int shown = 0;

            Console.WriteLine("10 last songs:");

            foreach (Song song in _songsHistory)
            {
                if (shown == 10)
                    break;

                Console.WriteLine(song + "\n");

                shown++;
            }

            shown = 0;

            Console.WriteLine();
            Console.WriteLine("4 last alboms:");

            foreach (Albom albom in _albomHistory)
            {
                if (shown == 4)
                    break;

                Console.WriteLine(albom + "\n");

                shown++;
            }
            
            Dictionary<Category, int> categories = new Dictionary<Category, int>();

            foreach (Song song in _songsHistory)
            {
                if (categories.ContainsKey(song.Category))
                    categories[song.Category]++;
                else
                    categories[song.Category] = 1;
            }

            List<KeyValuePair<Category, int>> categoriesSorted = new List<KeyValuePair<Category, int>>(categories);

            categoriesSorted.Sort((a, b) => b.Value.CompareTo(a.Value));

            Category TheMostLisenCategory = categoriesSorted[0].Key;

            if (categoriesSorted.Count == 1)
            {
                Console.WriteLine("The most category that you lisen the most: " + TheMostLisenCategory);
            }
            else
            {
                Category SecondMostLisenCategory = categoriesSorted[1].Key;

                Console.WriteLine("2 categories that you lisen the most: " + TheMostLisenCategory + ", " + SecondMostLisenCategory);
            }

            Dictionary<Creator, int> creators = new Dictionary<Creator, int>();

            foreach (Song song in _songsHistory)
            {
                if (creators.ContainsKey(song.Creator))
                    creators[song.Creator]++;
                else
                    creators[song.Creator] = 1;
            }

            Console.WriteLine();

            List<KeyValuePair<Creator, int>> creatorsSorted = new List<KeyValuePair<Creator, int>>(creators);

            creatorsSorted.Sort((a, b) => b.Value.CompareTo(a.Value));

            Creator TheMostLisenCreator = creatorsSorted[0].Key;


            if (creatorsSorted.Count == 1)
            {
                Console.WriteLine("Creator that you lisen the most: " + TheMostLisenCreator.FullName);
            }
            if (creatorsSorted.Count == 2)
            {
                Creator SecondMostLisenCreator = creatorsSorted[1].Key;

                Console.WriteLine("2 creators that you lisen the most: " + TheMostLisenCreator.FullName + ", " + SecondMostLisenCreator.FullName);
            }
            else
            {
                Creator SecondMostLisenCreator = creatorsSorted[1].Key;
                Creator ThreedMostLisenCreator = creatorsSorted[2].Key;

                Console.WriteLine("3 creators that you lisen the most: " + TheMostLisenCreator.FullName + ", " + SecondMostLisenCreator.FullName + ", " + ThreedMostLisenCreator.FullName);
            }

        }

        public override string ToString()
        {
            return base.ToString() + "Mail:" + Mail;
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj))
                return false;

            User other = (User)obj;

            return Mail == other.Mail;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + base.GetHashCode();
            hash = hash * 31 + Mail.GetHashCode();
            return hash;
        }
    }
}
