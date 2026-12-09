using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace CoreProject.Areas.Member.ViewComponents.Author
{
    public class AuthorNotification : ViewComponent
    {
        NotificationManager nm = new NotificationManager(new EfNotification());
        public IViewComponentResult Invoke()
        {
            var values = nm.GetLastThreeAndActiveNotification();
            return View(values);
        }
    }
}
