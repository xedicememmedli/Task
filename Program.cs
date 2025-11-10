using Task1.Models;
using Task1.Services;
namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Movie movie = new Movie("Die Hard", 1988, Genre.Action, false);
            Movie movie_2 = new Movie("The Hangover", 2009, Genre.Comedy, false);
            Movie movie_3 = new Movie("The Shawshank Redemption", 1994, Genre.Drama, false);
            Movie movie_4 = new Movie("The Conjuring", 2013, Genre.Horror, false);

            List<Movie> movies = new List<Movie> { movie, movie_2,movie_3,movie_4 };
            movies.ForEach(movie => movie.DisplayInfo());

            MovieManager.Add(movies);
            //Console.WriteLine(MovieManager.Show());
        }
    }
}
