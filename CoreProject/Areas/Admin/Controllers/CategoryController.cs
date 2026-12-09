using BusinessLayer.Concrete;
using BusinessLayer.ValidationRules;
using ClosedXML.Excel;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using X.PagedList;

namespace CoreProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        CategoryManager cm = new CategoryManager(new EfCategory());
        CategoryValidator cv = new CategoryValidator();
        public IActionResult Index(int page = 1)
        {
            var values = cm.List().ToPagedList(page, 10);
            return View(values);
        }
        [HttpGet]
        public IActionResult AddCategory()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddCategory(Category category)
        {
            ValidationResult result = cv.Validate(category);
            if (result.IsValid)
            {
                category.Status = true;
                cm.Add(category);
                return RedirectToAction("Index", "Category");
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
        public class ParamId
        {
            public int id { get; set; }
        }
        public IActionResult DeleteCategory([FromBody] ParamId request)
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
        public IActionResult UpdateCategory(int id)
        {
            var category = cm.GetById(id);
            return View(category);
        }
        [HttpPost]
        public IActionResult UpdateCategory(Category category)
        {
            var ctgry = cm.GetById(category.CategoryId);
            ctgry.Status = false;
            ctgry.Name=category.Name;
            ctgry.Description=category.Description;
            cm.Update(ctgry);
            return RedirectToAction("Index");
        }
        public IActionResult ExportCategory()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Categories");
                worksheet.Cell(1, 1).Value = "Category Name";
                worksheet.Cell(1, 2).Value = "Status";

                worksheet.Row(1).CellsUsed().Style.Font.SetBold();
                worksheet.Row(1).CellsUsed().Style.Font.SetFontSize(12);
                worksheet.Row(1).CellsUsed().Style.Fill.SetBackgroundColor(XLColor.LightGray);

                int rowCount = 2;
                foreach (var item in cm.List())
                {
                    worksheet.Cell(rowCount, 1).Value = item.Name;
                    if (item.Status == true)
                        worksheet.Cell(rowCount, 2).Value = "Active";
                    else
                        worksheet.Cell(rowCount, 2).Value = "Passive";

                    rowCount++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CategoryList.xlsx");
                }
            }
        }
    }
}
