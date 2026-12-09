using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CoreProject.Areas.Admin.ViewComponents.Statistic
{
    public class Statistic3 : ViewComponent
    {
        private readonly UserManager<AppUser> _user;

        public Statistic3(UserManager<AppUser> user)
        {
            _user = user;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _user.FindByNameAsync(User.Identity.Name);
            return View(user);
        }
    }
}
