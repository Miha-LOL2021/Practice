using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace MovieShop
{
    internal class MovieShop
    {
        public string ShopName { get; private set; }
        public List<PhysicalMovie> PhysicalMoviesList { get; private set; }
        public List<Client> ClientsList { get; private set; }
        

        public MovieShop(string shopName)
        {
            this.ShopName = shopName;
            this.PhysicalMoviesList = new List<PhysicalMovie>();
            this.ClientsList = new List<Client>();
        }

        public string AddMovieToList(PhysicalMovie physicalMovie)
        {
            PhysicalMoviesList.Add(physicalMovie);

            return $"The movie with name '{physicalMovie.Movie.MovieName}' was added to the list successfully";
        }

        public string BorrowMovie(PhysicalMovie physicalMovie, DateOnly date, Client client)
        {
            foreach (var movie in PhysicalMoviesList)
            {
                if (movie.Movie.MovieName == physicalMovie.Movie.MovieName && movie.Type == physicalMovie.Type)
                {
                    if (!movie.IsBorrowed)
                    {
                        if (client.Balance >= 0)
                        {
                            bool isClientInList = false;

                            movie.IsBorrowed = true;

                            movie.date = date;

                            client.BorrowedList.Add(physicalMovie);

                            foreach (var ClientFromList in ClientsList)
                            {
                                if (ClientFromList.Equals(client))
                                {
                                    isClientInList = true;
                                }
                            }

                            if (!isClientInList)
                                ClientsList.Add(client);

                            return $"The movie with name '{physicalMovie.Movie.MovieName}' was borrowed on client with the name '{client.Name}' successfully";
                        }

                        return $"You can't borrow any movie until you owe the store money";
                    }

                    return $"Movie with name '{physicalMovie.Movie.MovieName}' is already borrowed";
                }
            }

            return $"There is no such a movie with name '{physicalMovie.Movie.MovieName}'";
        }

        public string ReturnMovie(PhysicalMovie physicalMovie, DateOnly date, Client client)
        {
            foreach (var movie in PhysicalMoviesList)
            {
                if (movie.Movie.MovieName == physicalMovie.Movie.MovieName && movie.Type == physicalMovie.Type)
                {
                    foreach (var ClientFromList in ClientsList)
                    {
                        if (ClientFromList.Equals(client))
                        {
                            if (movie.IsBorrowed)
                            {
                                if (date.DayNumber >= movie.date.DayNumber)
                                {
                                    movie.IsBorrowed = false;

                                    decimal price = (date.DayNumber - movie.date.DayNumber) * movie.CostPerDay;

                                    client.SubstractFromBalance(price);

                                    if (client.Balance >= 0)
                                    {
                                        return $"The movie with name '{physicalMovie.Movie.MovieName}' was return successfully, price for {(date.DayNumber - movie.date.DayNumber)} days is ${price} and he is already debited from the balance ";
                                    }

                                    return $"You don't have enough money to pay for the movie on your balance. Now you owe ${client.Balance} to the shop";
                                }

                                return "You can't return a movie from the past.";
                            }

                            return $"Movie with name '{physicalMovie.Movie.MovieName}' isn't in the borrowed movies list";
                        }
                    }

                    return $"There is no such a client with name '{client.Name} {client.LastName}'";
                }                
            }

            return $"There is no such a movie with name '{physicalMovie.Movie.MovieName}'";
        }

        public override string ToString()
        {
            return "Shop name " + ShopName;
        }

        public override bool Equals(object? obj)
        {
            if (obj is MovieShop other)
                return ShopName == other.ShopName && PhysicalMoviesList.Equals(other.PhysicalMoviesList);

            return false;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(ShopName);

            if (PhysicalMoviesList != null)
            {
                foreach (var movie in PhysicalMoviesList)
                {
                    hash.Add(movie);
                }
            }

            return hash.ToHashCode();
        }
    }
}
