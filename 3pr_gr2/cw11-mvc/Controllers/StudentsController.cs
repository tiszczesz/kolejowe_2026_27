using cw11_mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw11_mvc.Controllers
{
    public class StudentsController : Controller
    {
        public List<Student> MyStudents { get; set; }
        // GET: StudentsController

        public StudentsController()
        {
            //UTWORZENIE LISTY STUDENTÓW
            MyStudents = new List<Student>
            {
                new Student { Id = 1, FirstName = "Jan", LastName = "Kowalski", Age = 20 },
                new Student { Id = 2, FirstName = "Anna", LastName = "Nowak", Age = 22 },
                new Student { Id = 3, FirstName = "Piotr", LastName = "Wiśniewski", Age = 21 }
            };
        }

        public ActionResult List()
        {
            //wysłanie listy studentów do widoku List.cshtml
            return View(MyStudents);
        }
        //otwarcie pustego formularza do dodania studenta
        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();
        }
        //wykonanie akcji dodania studenta do listy
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            MyStudents.Add(student);
            return RedirectToAction("List");
        }

    }
}
