using Microsoft.AspNetCore.Mvc;

namespace cw10_mvc.Controllers
{
    public class HomeController : Controller
    {
        // GET: HomeController
        public ActionResult Index()
        {
            return View();
        }
        public string Hello()
        {
            return "Hello Word";
        }
        public string MyDate()
        {
            return DateTime.Now.ToShortDateString();
        }
        public ActionResult List()
        {
            List<string> colors = 
            new(){"white", "black",
             "red", "blue", "yellow"};
            return View(colors);
        }

    }
}
