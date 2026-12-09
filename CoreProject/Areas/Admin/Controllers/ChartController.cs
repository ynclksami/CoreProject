using BusinessLayer.Concrete;
using CoreProject.Areas.Admin.Models;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ChartController : Controller
    {
        BlogManager bm = new BlogManager(new EfBlog());
        CategoryManager cm = new CategoryManager(new EfCategory());
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult CategoryChart()
        {
            List<CategoryClass> list = new List<CategoryClass>();

            var categories = cm.List();
            var blogs = bm.GetBlogListWithCategory();

            foreach (var item in categories)
            {
                list.Add(new CategoryClass
                {
                    categoryname = item.Name,
                    categorycount = 0
                });
            }

            foreach (var blog in blogs)
            {
                foreach (var category in list)
                {
                    if (blog.Category.Name == category.categoryname)
                    {
                        category.categorycount = category.categorycount + 1;
                    }
                }
            }

            return Json(new { jsonlist = list });
        }

        public IActionResult IndexStatic()
        {
            return View();
        }
        public IActionResult CategoryChartStatic()
        {
            List<CategoryClass> list = new List<CategoryClass>();

            list.Add(new CategoryClass
            {
                categoryname = "Teknoloji",
                categorycount = 10
            });
            list.Add(new CategoryClass
            {
                categoryname = "Yazılım",
                categorycount = 15
            });
            list.Add(new CategoryClass
            {
                categoryname = "Spor",
                categorycount = 5
            });
            return Json(new { jsonlist = list });

        }
    }
}
