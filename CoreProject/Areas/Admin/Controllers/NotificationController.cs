using BusinessLayer.Concrete;
using BusinessLayer.ValidationRules;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class NotificationController : Controller
    {
        NotificationManager nm = new NotificationManager(new EfNotification());
        NotificationValidator nv = new NotificationValidator();
        public IActionResult NotificationList()
        {
            var values = nm.List();
            return View(values);
        }
        [HttpGet]
        public IActionResult AddNotification()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddNotification(Notification notification)
        {
            ValidationResult result = nv.Validate(notification);
            if (result.IsValid)
            {
                notification.Status = true;
                notification.Date = DateTime.Parse(DateTime.Now.ToShortDateString());
                nm.Add(notification);
                return RedirectToAction("NotificationList", "Notification");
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
        public IActionResult DeleteNotification(int id)
        {
            var values = nm.GetById(id);
            nm.Delete(values);
            return RedirectToAction("NotificationList");
        }
        [HttpGet]
        public IActionResult UpdateNotification(int id)
        {
            var notification = nm.GetById(id);
            return View(notification);
        }
        [HttpPost]
        public IActionResult UpdateNotification(Notification notification)
        {
            var ndfc = nm.GetById(notification.NotificationId);
            ndfc.Type = notification.Type;
            ndfc.Symbol = notification.Symbol;
            ndfc.Color = notification.Color;
            ndfc.Detail = notification.Detail;
            nm.Update(ndfc);
            return RedirectToAction("NotificationList");
        }
    }
}
