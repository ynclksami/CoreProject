using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreProject.ViewComponents.Comment
{
    public class CommentListByBlog : ViewComponent
    {
        //Bloglara yapılan yorumu listeler
        CommentManager cm = new CommentManager(new EfComment());
        public IViewComponentResult Invoke(int id)
        {
            var values = cm.GetAll(id).Where(x=>x.Status==true).OrderByDescending(y=>y.CreDate);
            return View(values);
        }
    }
}
