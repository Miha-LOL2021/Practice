using System;
using System.Collections.Generic;
using System.Text;

namespace MovieShop
{
    internal class PhysicalMovie
    {
        public Movie Movie { get; private set; }
        public TypeEnum Type { get; private set; }
        public decimal CostPerDay { get; private set; }
        public DateOnly date { get; set; }

        public bool IsBorrowed = false;
        
        public PhysicalMovie (Movie movie, TypeEnum type, decimal cost)
        {
            this.Movie = movie;
            this.Type = type;

            if (cost >= 0)
                this.CostPerDay = cost;
            else if (cost >= 9999)
                this.CostPerDay = 9999;
            else
                this.CostPerDay = 0;
        }

        public override string ToString()
        {
            return Movie.ToString() + $": Type {Type}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is PhysicalMovie other)
                return Movie.Equals(other.Movie) && Type == other.Type; ;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Movie, Type);
        }
    }
}
