using Microsoft.AspNetCore.Mvc;

namespace Level_2___Intermediate_Integration.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}