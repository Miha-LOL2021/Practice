using System;
using System.Collections.Generic;
using System.Text;

namespace MovieShop
{
    internal class Movie
    {
        public string MovieName { get; private set; }
        public int ReleaseDate { get; private set; }
        public string ActorsNames { get; private set; }
        public string DirectorName { get; private set; }
        public GenreEnum Genre { get; private set; }

        public Movie(string movieName, int releaseYear, string directorName, GenreEnum genre, string actorsNames)
        {
            this.MovieName = movieName;
            this.ReleaseDate = releaseYear;
            this.DirectorName = directorName;
            this.Genre = genre;
            this.ActorsNames = actorsNames;
        }



        public override string ToString()
        {
            return $"Movie name {MovieName}: Release date {ReleaseDate}: Actors names {ActorsNames}: Director name {DirectorName}: Genre {Genre}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Movie other)
                return MovieName == other.MovieName && ReleaseDate == other.ReleaseDate && ActorsNames == other.ActorsNames && DirectorName == other.DirectorName && Genre == other.Genre;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(MovieName, ReleaseDate, ActorsNames, DirectorName, Genre);
        }
    }   
}