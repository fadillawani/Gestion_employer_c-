using Microsoft.AspNetCore.Mvc;
namespace Controllers
{

    public class EmployerController : Controller
    {
        [HttpGet]
        public IActionResult Load()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create()
        {
            return View();
        }
    }
}
