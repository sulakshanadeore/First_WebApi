using Microsoft.AspNetCore.Mvc;

namespace First_WebApi.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
