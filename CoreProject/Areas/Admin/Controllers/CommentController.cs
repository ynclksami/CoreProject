using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;

namespace CoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CommentController : Controller
    {
        CommentManager cm = new CommentManager(new EfComment());
        public IActionResult Index(int page = 1)
        {
            var comments = cm.GetCommentListWithBlog().ToPagedList(page, 10);
            return View(comments);
        }
        public class ParamId
        {
            public int id { get; set; }
        }
        public IActionResult DeleteComment([FromBody] ParamId request)
        {
            var value = cm.GetById(request.id);
            if (value.Status == true)
                value.Status = false;
            else
                value.Status = true;
            cm.Update(value);
            return Json(value);
        }
        [HttpGet]
        public IActionResult UpdateComment(int id)
        {
            var comment = cm.GetById(id);
            return View(comment);
        }
        [HttpPost]
        public IActionResult UpdateComment(Comment comment)
        {
            var cmd = cm.GetById(comment.CommentId);
            cmd.UserName = comment.UserName;
            cmd.Image = comment.Image;         
            cm.Update(cmd);
            return RedirectToAction("Index");
        }
    }
}
