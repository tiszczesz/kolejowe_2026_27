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

    }
}
