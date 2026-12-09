using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreProject.ViewComponents.Blog
{
    public class AuthorLastBlog : ViewComponent
    {
        BlogManager bm = new BlogManager(new EfBlog());
        public IViewComponentResult Invoke(int id)
        {
            var values = bm.GetBlogListByAuthor(id).TakeLast(3).ToList();
            return View(values);
        }
    }
}
