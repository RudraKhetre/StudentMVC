using BAL;
using Microsoft.AspNetCore.Mvc;
using StudentMVC.Models;

namespace StudentMVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly BusinessLogic bl = new BusinessLogic();

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            bool saveToDB = student.SaveOption == "DB";
            bl.SaveStudent(student.Name, student.Age, saveToDB);

            ViewBag.Message = "Student saved successfully!";
            return View();
        }
    }
}

