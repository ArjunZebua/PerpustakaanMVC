using Microsoft.AspNetCore.Mvc;

namespace Perpustakaan.Controllers
{
    public class HomeAdmin : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
