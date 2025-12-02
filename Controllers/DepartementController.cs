using Microsoft.AspNetCore.Mvc;
namespace Controllers
{

    public class DepartementController : Controller
    {
        [HttpGet]
        public IActionResult Index()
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
