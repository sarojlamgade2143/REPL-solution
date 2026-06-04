using Microsoft.AspNetCore.Mvc;
using REPL_solution.Data;
using REPL_solution.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace REPL_solution.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDBContext _db;
        public HomeController(ApplicationDBContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<Category> objCategoryList = _db.Categories.ToList();
            return View(objCategoryList);
        }



        //public IActionResult Index()
        //{
        //    var categories = _db.Categories
        //        .Include(c => c.Children)
        //        .ToList();

        //    foreach (var category in categories)
        //    {
        //        Console.WriteLine(
        //            $"{category.Name} -> Children Count: {category.Children.Count}");
        //    }

        //    return View(categories);
        //}
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult DropDown()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
