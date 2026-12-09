using Microsoft.AspNetCore.Mvc;

namespace CoreProject.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Error404(int code)
        {
            return View();
        }
        public IActionResult Error403()
        {
            return View();
        }
    }
}
