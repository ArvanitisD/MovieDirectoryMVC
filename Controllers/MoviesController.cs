using Microsoft.AspNetCore.Mvc;
using Movie_Directory_MVC_.Models;
using Movie_Directory_MVC_.Services;
using System.Security.Cryptography.X509Certificates;

namespace Movie_Directory_MVC_.Controllers
{
    public class MoviesController : Controller
    {

        private readonly MovieService _movieService;
        public MoviesController(MovieService movieService)
        {
            _movieService = movieService;
        }
        public IActionResult Index()
        {
            return View(_movieService.Movies);
        }
        public IActionResult Details(int id)
        {
            var movie = _movieService.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return NotFound();
            return View(movie);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Movie();
            return View(model);
        }
        [HttpPost]
        public IActionResult Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                // Add the movie to the database or perform any necessary actions
                return View(movie);
            }
            _movieService.AddMovie(movie);

            return View(movie);
        }
    }
}