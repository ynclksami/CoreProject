using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AuthorController : Controller
    {
        AuthorManager am = new AuthorManager(new EfAuthor());
        public class ParamId
        {
            public int id { get; set; }
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SaveAuthor([FromBody] Author author)
        {
            if (author.AuthorId > 0)
            {
                var value = am.GetById(author.AuthorId);
                author.Status = value.Status;
                am.Update(author);
            }
            else
            {
                author.Status = true;
                am.Add(author);
            }

            var result = JsonConvert.SerializeObject(author);
            return Json(result);
        }
        public IActionResult GetAuthorList()
        {
            var authors = am.List();
            var result = JsonConvert.SerializeObject(authors);
            return Json(result);
        }

        public IActionResult GetAuthorById(int id)
        {
            var author = am.GetById(id);
            var result = JsonConvert.SerializeObject(author);
            return Json(result);
        }
        [HttpPost]
        public IActionResult DeleteAuthor([FromBody] ParamId request)
        {
            var author = am.GetById(request.id);
            author.Status = (author.Status == false) ? true : false;
            am.Update(author);
            return Json(author);
        }
    }
}
