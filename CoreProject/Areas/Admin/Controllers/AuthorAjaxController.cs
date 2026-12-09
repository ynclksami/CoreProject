using CoreProject.Areas.Admin.Models;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace CoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AuthorAjaxController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AuthorList()
        {
            var jsonAutors = JsonConvert.SerializeObject(authors);
            return Json(jsonAutors);
        }
        public IActionResult GetAuthorByID(int authorid)
        {
            var findauthor = authors.FirstOrDefault(x => x.ID == authorid);
            var jsonAuthors = JsonConvert.SerializeObject(findauthor);
            return Json(jsonAuthors);
        }
        [HttpPost]
        public IActionResult AddAuthor(AuthorClass authorClass)
        {
            authors.Add(authorClass);
            var jsonAuthors = JsonConvert.SerializeObject(authors);
            return Json(jsonAuthors);
        }

        public IActionResult DeleteAuthor(int id)
        {
            var author = authors.FirstOrDefault(x => x.ID == id);
            authors.Remove(author);

            return Json(author);
        }

        public IActionResult UpdateAuthor(AuthorClass authorClass)
        {
            var author = authors.FirstOrDefault(x => x.ID == authorClass.ID);
            author.Name = authorClass.Name;
            var jsonAuthor = JsonConvert.SerializeObject(authorClass);
            return Json(jsonAuthor);

        }
        public static List<AuthorClass> authors = new List<AuthorClass>
        {
            new AuthorClass
            {
                ID = 1,
                Name="Sami Yencilek"
            },
            new AuthorClass
            {
                ID = 2,
                Name="Burcu Yencilek"
            },
            new AuthorClass
            {
                ID = 3,
                Name="Ahmet Eymen Yencilek"
            },
             new AuthorClass
            {
                ID = 4,
                Name="Ayşenur Yencilek"
            },
        };
    }
}
