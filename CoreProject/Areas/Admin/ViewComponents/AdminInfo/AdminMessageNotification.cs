using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CoreProject.Areas.Admin.ViewComponents.AdminInfo
{
    public class AdminMessageNotification : ViewComponent
    {
        Message2Manager mm = new Message2Manager(new EfMessage2());
        private readonly UserManager<AppUser> _userManager;

        public AdminMessageNotification(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var values = mm.GetInboxListByAuthorLastThreeAndUnread(user.Id);
            ViewBag.MessageCount = mm.GetInboxUnReadMessageCount(user.Id);
            return View(values);
        }
    }
}
