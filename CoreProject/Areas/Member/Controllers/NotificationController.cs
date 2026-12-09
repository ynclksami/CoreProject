using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace CoreProject.Areas.Member.Controllers
{
    [Area("Member")]
    public class NotificationController : Controller
    {
        NotificationManager nm = new NotificationManager(new EfNotification());
        public IActionResult NotificationList()
        {
            var values = nm.List();
            return View(values);
        }
    }
}
