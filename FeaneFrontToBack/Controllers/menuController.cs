using Microsoft.AspNetCore.Mvc;

namespace FeaneFrontToBack.Controllers
{
    public class menuController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
