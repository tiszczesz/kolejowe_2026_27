using cw10_mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw10_mvc.Controllers
{
    public class MoviesController : Controller
    {
        // GET: MoviesController
        public ActionResult List()
        {
            List<Movie> movies = new()
            {
                new Movie { Id = 1, Title = "Inception",
                Director = "Christopher Nolan", Year = 2010 },
                new Movie { Id = 2, Title = "The Matrix",
                Director = "The Wachowskis", Year = 1999 },
                new Movie { Id = 3, Title = "Interstellar",
                Director = "Christopher Nolan", Year = 2014 }
            };
            //widok wyświetli wszystkie filmy w tabli
            return View(movies);
        }

    }
}
