using Movie_Directory_MVC_.Models;

namespace Movie_Directory_MVC_.Services
{
    public class MovieService
    {
        public List<Movie> Movies { get; }

        public MovieService()
        {
            Movies = new List<Movie>
            {
                new Movie { Id = 1, Title = "Inception", ReleaseYear = 2010, Genre = "Sci-Fi", Rating = 9.0 },
                new Movie { Id = 2, Title = "Interstellar", ReleaseYear = 2014,Genre = "Sci-Fi", Rating = 8.6 },
                new Movie { Id = 4, Title = "The Matrix", ReleaseYear = 1999, Genre = "Sci-Fi", Rating = 8.7 },
                new Movie { Id = 5, Title = "Gladiator", ReleaseYear = 2000, Genre = "Drama", Rating = 8.5 },
                new Movie { Id = 3, Title = "The Dark Knight", ReleaseYear = 2008, Genre = "Action", Rating = 9.1 },
                new Movie { Id = 6, Title = "Fight Club", ReleaseYear = 1999, Genre = "Drama", Rating = 8.8 },
                new Movie { Id = 7, Title = "Pulp Fiction", ReleaseYear = 1994, Genre = "Crime", Rating = 8.9 },
                new Movie { Id = 8, Title = "Forrest Gump", ReleaseYear = 1994, Genre = "Drama", Rating = 8.8 },
                new Movie { Id = 9, Title = "The Shawshank Redemption", ReleaseYear = 1994, Genre = "Drama", Rating = 9.3 },
                new Movie { Id = 10, Title = "The Godfather", ReleaseYear = 1972, Genre = "Crime", Rating = 9.2 }
            };
        }
        public void AddMovie(Movie movie) 
        {
            // Finds the next available ID by checking the current maximum ID in the list and adding 1.
            // If the list is empty, it starts with ID 1.
            var nextId = Movies.Any() ? Movies.Max(m => m.Id) + 1 : 1;
            movie.Id = nextId;
            Movies.Add(movie);
        }
    }
}
