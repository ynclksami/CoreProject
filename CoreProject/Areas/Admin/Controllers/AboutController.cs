using BusinessLayer.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AboutController : Controller
    {
        AboutManager aboutManager = new AboutManager(new EfAbout());
        [HttpGet]
        public IActionResult Index()
        {
            var values = aboutManager.GetById(1);
            return View(values);
        }
        [HttpPost]
        public IActionResult Index(About a)
        {
            aboutManager.Update(a);
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
