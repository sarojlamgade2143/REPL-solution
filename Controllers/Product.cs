using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using REPL_solution.Data;
using REPL_solution.Models;
using System.Diagnostics;

namespace REPL_solution.Controllers
{
    public class ProductController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDBContext _db;
        public ProductController(ApplicationDBContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product obj, IFormFile imageFile)
        {
            Console.WriteLine("POST HIT");
            if (!ModelState.IsValid)
            {
                ViewBag.objCategoryList = new SelectList(
                    _db.Categories.ToList(),
                    "Id",
                    "Name"
                );

                return View(obj);
            }

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string fileName = Guid.NewGuid().ToString() +
                                      Path.GetExtension(imageFile.FileName);

                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    obj.ImagePath = "/images/" + fileName;
                }

                _db.Products.Add(obj);
                var result = _db.SaveChanges();

                Console.WriteLine("Rows saved: " + result);

                TempData["success"] = "Product created successfully";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                TempData["error"] = ex.Message;

                ViewBag.objCategoryList = new SelectList(
                    _db.Categories.ToList(),
                    "Id",
                    "Name"
                );

                return View(obj);
            }
        }
    }
}
