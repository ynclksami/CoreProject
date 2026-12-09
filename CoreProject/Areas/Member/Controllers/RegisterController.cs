using BusinessLayer.Concrete;
using BusinessLayer.ValidationRules;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace CoreProject.Areas.Member.Controllers
{
    [AllowAnonymous]
    [Area("Member")]
    public class RegisterController : Controller
    {
        AuthorManager wm = new AuthorManager(new EfAuthor());
        CityManager cm = new CityManager(new EfCity());

        [HttpGet]
        public IActionResult Index()
        {
            List<SelectListItem> cities = (from x in cm.List()
                                           select new SelectListItem
                                           {
                                               Text = x.CityName,
                                               Value = x.CityId.ToString()
                                           }).ToList();

            ViewBag.Cities = cities;
            return View();
        }
        [HttpPost]
        public IActionResult Index(Author author, string ConfirmPassword)
        {
            AuthorValidator wv = new AuthorValidator();
            ValidationResult result = wv.Validate(author);
            if (result.IsValid && (author.Password == ConfirmPassword))
            {
                author.Status = true;
                wm.Add(author);
                return RedirectToAction("Index", "Blog");
            }
            else if (author.Password != ConfirmPassword)
            {
                ModelState.AddModelError("Password", "Passwords do not match, please try again");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(item.PropertyName, item.ErrorMessage);
                }
            }
            List<SelectListItem> cities = (from x in cm.List()
                                           select new SelectListItem
                                           {
                                               Text = x.CityName,
                                               Value = x.CityId.ToString()
                                           }).ToList();

            ViewBag.Cities = cities;

            return View();
        }
    }
}
