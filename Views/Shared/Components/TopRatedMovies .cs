using Microsoft.AspNetCore.Mvc;
using Movie_Directory_MVC_.Services;

namespace Movie_Directory_MVC_.ViewComponents
{
    public class TopRatedMoviesViewComponent : ViewComponent
    {
        private readonly MovieService _movieService;

        public TopRatedMoviesViewComponent(MovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke(int count = 3)
        {
            var movies = _movieService.Movies
                .OrderByDescending(m => m.Rating)
                .Take(count)
                .ToList();

            return View(movies);
        }
    }
}
