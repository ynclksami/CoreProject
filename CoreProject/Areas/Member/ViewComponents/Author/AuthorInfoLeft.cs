using EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CoreProject.Areas.Member.ViewComponents.Author
{
    public class AuthorInfoLeft : ViewComponent
    {
        private readonly UserManager<AppUser> _user;

        public AuthorInfoLeft(UserManager<AppUser> user)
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
