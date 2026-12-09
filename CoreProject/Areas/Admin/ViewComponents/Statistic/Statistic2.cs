using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace CoreProject.Areas.Admin.ViewComponents.Statistic
{
    public class Statistic2 : ViewComponent
    {
        BlogManager bm = new BlogManager(new EfBlog());
        public IViewComponentResult Invoke()
        {
            var value = bm.List().TakeLast(1).ToList();
            return View(value);
        }
    }
}
