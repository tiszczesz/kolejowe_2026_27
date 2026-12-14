using Microsoft.AspNetCore.Mvc;

namespace cw12_files.Controllers
{
    public class BooksController : Controller
    {
        // GET: BooksController
        public ActionResult List()
        {
            return View();
        }

    }
}
