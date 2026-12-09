using BusinessLayer.Concrete;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CoreProject.ViewComponents.Blog
{
    public class CategoryList : ViewComponent
    {
        CategoryManager cm = new CategoryManager(new EfCategory());
        BlogManager bm = new BlogManager(new EfBlog());
        private readonly UserManager<AppUser> _user;

        public CategoryList(UserManager<AppUser> user)
        {
            _user = user;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _user.FindByNameAsync(User.Identity.Name);
            var values = bm.GetBlogListWithCategory().Where(x => x.AuthorId == user.Id);
            return View(values);
        }
    }
}
