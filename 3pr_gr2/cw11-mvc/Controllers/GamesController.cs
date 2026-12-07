using cw11_mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw11_mvc.Controllers
{
    public class GamesController : Controller
    {
        // GET: GamesController
        public ActionResult List()
        {
            List<Game> games = new()
            {
                new Game { Id = 1, Title = "The Witcher 3: Wild Hunt", Genre = "RPG", Year = 2015, Price = 129.99m },
                new Game { Id = 2, Title = "Minecraft", Genre = "Sandbox", Year = 2011, Price = 99.99m },
                new Game { Id = 3, Title = "Portal 2", Genre = "Puzzle", Year = 2011, Price = 39.99m },
                new Game { Id = 4, Title = "Stardew Valley", Genre = "Simulation", Year = 2016, Price = 54.99m },
                new Game { Id = 5, Title = "Hades", Genre = "Roguelike", Year = 2020, Price = 89.99m },
                new Game { Id = 6, Title = "Cyberpunk 2077", Genre = "RPG", Year = 2020, Price = 199.99m },
                new Game { Id = 7, Title = "Red Dead Redemption 2", Genre = "Action-adventure", Year = 2018, Price = 149.99m },
                new Game { Id = 8, Title = "Civilization VI", Genre = "Strategy", Year = 2016, Price = 119.99m },
                new Game { Id = 9, Title = "Hollow Knight", Genre = "Metroidvania", Year = 2017, Price = 59.99m },
                new Game { Id = 10, Title = "Forza Horizon 5", Genre = "Racing", Year = 2021, Price = 179.99m }
            };
            return View();
        }

    }
}
