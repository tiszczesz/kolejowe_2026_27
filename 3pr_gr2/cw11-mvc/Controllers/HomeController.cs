using Microsoft.AspNetCore.Mvc;

namespace cw11_mvc.Controllers
{
    public class HomeController : Controller
    {
        // GET: HomeController
        // domena/Home/Index
        public ActionResult Index()
        {
            return View();
        }
        public string GetName()
        {
            return "Jan Kowalski";
        }
        public string GetDate()
        {
            return DateTime.Now.ToString();
        }
        

    }
}
