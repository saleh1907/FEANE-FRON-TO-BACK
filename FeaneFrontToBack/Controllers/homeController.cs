using Microsoft.AspNetCore.Mvc;

namespace FeaneFrontToBack.Controllers
{
    public class homeController : Controller
    {
        public IActionResult Index()
        {
            return View("Index");
        }
    }
}
