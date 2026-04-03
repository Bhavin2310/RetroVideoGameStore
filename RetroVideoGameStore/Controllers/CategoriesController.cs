using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RetroVideoGameStore.Models;

namespace RetroVideoGameStore.Controllers
{
    public class CategoriesController : Controller
    {
        public IActionResult Index()
        {
            var categories = new List<Category>();

            for (int i = 1; i <= 10; i++)
            {
                categories.Add(new Category
                {
                    ID = i,
                    Name = " Category " + i.ToString()
                });
            }

            return View(categories);
        }

        public IActionResult Browse(string categoryName)
        {
            ViewBag.categoryName = categoryName;
            return View();
        }

        [HttpGet]
        public IActionResult AddCategory()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddCategory(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            return RedirectToAction("Index");
        }
    }
}