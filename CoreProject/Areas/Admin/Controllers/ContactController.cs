using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ContactController : Controller
    {
        ContactManager cm = new ContactManager(new EfContact());
        public IActionResult Index()
        {
            var values = cm.List();
            return View(values);
        }
        public IActionResult Details(int id)
        {
            var values = cm.GetById(id);
            return View(values);
        }
        public IActionResult DeleteContact(int id)
        {
            var values = cm.GetById(id);
            cm.Delete(values);
            return RedirectToAction("Index");
        }
    }
}
