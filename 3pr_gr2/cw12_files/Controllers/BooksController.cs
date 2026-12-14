using cw12_files.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw12_files.Controllers
{
    public class BooksController : Controller
    {
        private IRepoBooks _repo;
        public BooksController(IRepoBooks repo)
        {
            _repo = repo;
        }
        // GET: BooksController
        public ActionResult List()
        {
            var books = _repo.GetAll();
            return View(books);
        }
        [HttpGet]
        public IActionResult AddBook()
        {
            return View();
        }
         [HttpPost]
        public IActionResult AddBook(Book book)
        {
            if (ModelState.IsValid)
            {
                _repo.InsertBook(book);
                return RedirectToAction(nameof(List));
            }
            return View();
        }

    }
}
