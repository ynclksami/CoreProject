using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace CoreProject.Areas.Member.ViewComponents.Dashboard
{
    public class CategoryListDashboard : ViewComponent
    {
        CategoryManager cm = new CategoryManager(new EfCategory());
        public IViewComponentResult Invoke()
        {
            var values = cm.List().Where(x => x.Status == true).TakeLast(10).ToList();
            return View(values);
        }
    }
}
