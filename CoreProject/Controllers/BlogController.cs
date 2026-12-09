using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreProject.Controllers
{
    [AllowAnonymous]
    public class BlogController : Controller
    {
        BlogManager bm = new BlogManager(new EfBlog());
        UserManager um = new UserManager(new EfUser());
        CommentManager cm = new CommentManager(new EfComment());
        NewsLetterManager nlm = new NewsLetterManager(new EfNewsLetter());
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.commentcount = cm.GetCommentListWithBlog().Count();
            var values = bm.GetBlogListWithCategory().Where(x => x.Status == true).ToList();
            return View(values);
        }
        [HttpPost]
        public IActionResult Index(string blog)
        {
            List<Blog> values = new List<Blog>();

            values = bm.GetBlogListWithCategory().Where(x => x.Title.ToLower().Trim().Contains(blog.ToLower().Trim()) || x.BlogContent.ToLower().Trim().Contains(blog.ToLower().Trim()) || x.Category.Name.ToLower().Trim().Contains(blog.ToLower().Trim())).ToList();

            return View(values);
        }
        public IActionResult BlogDetails(int id)
        {
            ViewBag.id = id;
            ViewBag.comment = bm.GetBlogCommentCount(id);
            var values = bm.GetById(id);
            var author = um.GetById(values.AuthorId);
            if (author == null)
            {
                ViewBag.author = "Kayıtlı Yazar Yok...";
            }
            else
            {
                ViewBag.author = author.Name + " " + author.Surname;
            }

            return View(values);
        }
        [HttpGet]
        public PartialViewResult PartialAddComment()
        {
            return PartialView();
        }
        [HttpPost]
        public JsonResult AddComment([FromBody] Comment comment)
        {
            comment.Status = false;
            comment.CreDate = DateTime.Now;
            cm.Add(comment);
            return Json(comment);
        }
        [HttpGet]
        public PartialViewResult SubscribeMail()
        {
            return PartialView();
        }
        [HttpPost]
        public JsonResult SubscribeMail([FromBody] NewsLetter data)
        {
            data.Status = true;
            nlm.Add(data);
            return Json(data);
        }
    }
}
