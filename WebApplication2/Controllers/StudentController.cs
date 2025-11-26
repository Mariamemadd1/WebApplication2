namespace WebApplication2.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using WebApplication2.Models;
    

    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View(Student.StudentList);
        }

        public IActionResult Details(int id)
        {
            var student = Student.StudentList.FirstOrDefault(x => x.Id == id);
            return View(student);
        }
    }

}
