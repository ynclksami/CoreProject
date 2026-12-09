using BusinessLayer.Concrete;
using BusinessLayer.ValidationRules;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using FluentValidation.Results;
using System.Linq;
using DataAccessLayer.Concrete;

namespace CoreProject.Areas.Member.Controllers
{
    [Area("Member")]
    public class BlogController : Controller
    {
        BlogManager bm = new BlogManager(new EfBlog());
        CategoryManager cm = new CategoryManager(new EfCategory());
        private readonly UserManager<AppUser> _userManager;

        public BlogController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> BlogListByAuthor()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var blogs = bm.GetBlogListWithCategoryByAuthor(user.Id);
            return View(blogs);
        }
        [HttpGet]
        public IActionResult AddBlog() 
        {
            IEnumerable<SelectListItem> categories = (from x in cm.List()
                                               select new SelectListItem
                                               {
                                                   Text = x.Name,
                                                   Value = x.CategoryId.ToString()
                                               }).ToList();
            ViewBag.c = categories;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddBlog(Blog blog)
        {
            Context c = new Context();
            var user = await _userManager.FindByNameAsync(User.Identity.Name); 
            var AuthorId=c.Blogs.Where(x=>x.AuthorId==user.Id).Select(y=>y.AuthorId).FirstOrDefault();
            BlogValidator bv = new BlogValidator();
            ValidationResult result = bv.Validate(blog);
            
            if (result.IsValid)
            {
                blog.Status = true;
                blog.CreDate = DateTime.Parse(DateTime.Now.ToShortDateString());
                blog.AuthorId = AuthorId;
                bm.Add(blog);
                return RedirectToAction("BlogListByAuthor", "Blog", new { area = "Member" });
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(item.PropertyName, item.ErrorMessage);
                }
            }
            return View();
        }
        public class ParamBlogId
        {
            public int id { get; set; }
        }
        public IActionResult DeleteBlog([FromBody] ParamBlogId request)
        {
            var blog = bm.GetById(request.id);
            blog.Status = (blog.Status == false) ? true : false;
            bm.Update(blog);
            return Json(blog);
        }
        [HttpGet]
        public IActionResult UpdateBlog(int id)
        {
            List<SelectListItem> categories = (from x in cm.List()
                                               select new SelectListItem
                                               {
                                                   Text = x.Name,
                                                   Value = x.CategoryId.ToString()
                                               }).ToList();

            ViewBag.c = categories;
            var blog = bm.GetById(id);
            return View(blog);
        }
        [HttpPost]
        public IActionResult UpdateBlog(Blog blog)
        {
            var nowBlog = bm.GetById(blog.BlogId);
            blog.Status = nowBlog.Status;
            blog.AuthorId = nowBlog.AuthorId;
            blog.BlogRatingId = nowBlog.BlogRatingId;
            blog.CreDate = nowBlog.CreDate;
            bm.Update(blog);
            return RedirectToAction("BlogListByAuthor");
        }
    }
}
