using cw11_mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw11_mvc.Controllers
{
    public class StudentsController : Controller
    {
        // GET: StudentsController
        public ActionResult List()
        {
            //UTWORZENIE LISTY STUDENTÓW
            var students = new List<Student>
            {
                new Student { Id = 1, FirstName = "Jan", LastName = "Kowalski", Age = 20 },
                new Student { Id = 2, FirstName = "Anna", LastName = "Nowak", Age = 22 },
                new Student { Id = 3, FirstName = "Piotr", LastName = "Wiśniewski", Age = 21 }
            };
            //wysłanie listy studentów do widoku List.cshtml
            return View(students);
        }

    }
}
