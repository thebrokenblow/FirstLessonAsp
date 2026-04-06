using FirstLesson.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstLesson.Controllers;

public class HomeController : Controller
{
    /// <summary>
    /// Конечная точка
    /// </summary>
    /// <returns></returns>
    public IActionResult Index()
    {
        var person = new Person
        {
            Name = "Роман",
            Surname = "Алексеев",
            Age = 18
        };

        return View(person);
    }
}
