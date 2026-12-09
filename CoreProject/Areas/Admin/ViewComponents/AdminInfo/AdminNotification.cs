using BusinessLayer.Concrete;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CoreProject.Areas.Admin.ViewComponents.AdminInfo
{
    public class AdminNotification : ViewComponent
    {
        NotificationManager nm = new NotificationManager(new EfNotification());
        public IViewComponentResult Invoke()
        {
            Context c = new Context();
            ViewBag.v1 = c.Notifications.Count();
            var values = nm.GetLastThreeAndActiveNotification();
            return View(values);
        }
    }
}
