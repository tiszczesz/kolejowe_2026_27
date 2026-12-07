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
                Director = "Christopher Nolan", Year = 2014 },
                new Movie { Id = 4, Title = "The Shawshank Redemption",
                Director = "Frank Darabont", Year = 1994 },
                new Movie { Id = 5, Title = "Pulp Fiction",
                Director = "Quentin Tarantino", Year = 1994 },
                new Movie { Id = 6, Title = "The Godfather",
                Director = "Francis Ford Coppola", Year = 1972 },
                new Movie { Id = 7, Title = "Parasite",
                Director = "Bong Joon-ho", Year = 2019 },
                new Movie { Id = 8, Title = "The Lord of the Rings: The Fellowship of the Ring",
                Director = "Peter Jackson", Year = 2001 },
                
            };
            //widok wyświetli wszystkie filmy w tabli
            return View(movies);
        }

    }
}
