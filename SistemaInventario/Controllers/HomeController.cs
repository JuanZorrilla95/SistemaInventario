using Microsoft.AspNetCore.Mvc;

namespace SistemaInventario.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}