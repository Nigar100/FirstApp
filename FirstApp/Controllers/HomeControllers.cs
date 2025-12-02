using FirstApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstApp.Controllers
{
    public class HomeControllers: Controller
    {
        List <Student> students = new List<Student>()
        {
            new Student(){Id=1, Name="Alice", Age=20},
            new Student(){Id=2, Name="Bob", Age=22},
            new Student(){Id=3, Name="Charlie", Age=23}
        };
        Car car = new Car() { Name = "Toyota" };

        public HomeControllers(List<Student> students)
        {
            this.students = students;
        }

        public IActionResult Index()
        {
            return View(car);
        }
    }
}
