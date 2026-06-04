using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using REPL_solution.Data;
using REPL_solution.Models;

namespace REPL_solution.Controllers
{
    public class CategoryController : Controller
    {

        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDBContext _db;
        public CategoryController(ApplicationDBContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<Category> objCategoryList = _db.Categories.ToList();
            return View(objCategoryList);
        }
        public IActionResult Detail(int id)
        {
            var category = _db.Categories.FirstOrDefault(x => x.Id == id);

            var children = _db.Categories
                .Where(x => x.ParentId == id)
                .ToList();
            Console.WriteLine($"Children Count = {children.Count}");

            @ViewBag.Children = children;

            return View(category);
        }

        public IActionResult Create()
        {
            ViewBag.objCategoryList = new SelectList(
                _db.Categories.ToList(),
                "Id",
                "Name"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category obj, IFormFile imageFile)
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

                _db.Categories.Add(obj);
                var result = _db.SaveChanges();

                Console.WriteLine("Rows saved: " + result);

                TempData["success"] = "Category created successfully";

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
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var categoryFromDb = _db.Categories.FirstOrDefault(x => x.Id == id);

            if (categoryFromDb == null)
            {
                return NotFound();
            }
            if (categoryFromDb! == null)
            {

            }
            return View(categoryFromDb);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category obj, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = "Invalid data";
                return View(obj);
            }

            var categoryFromDb = _db.Categories.FirstOrDefault(x => x.Id == obj.Id);

            if (categoryFromDb == null)
            {
                return NotFound();
            }
            if (file != null && file.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Delete old image
                if (!string.IsNullOrEmpty(categoryFromDb.ImagePath))
                {
                    string oldImagePath = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        categoryFromDb.ImagePath.TrimStart('/'));

                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                categoryFromDb.ImagePath = $"/images/{fileName}";
            }

            categoryFromDb.Name = obj.Name; // update only required fields
            categoryFromDb.Description = obj.Description;
            categoryFromDb.ParentId = obj.ParentId;


            _db.SaveChanges();

            TempData["success"] = "Category edited successfully";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            Category? CategoryfromDb = _db.Categories.Find(Id);
            return View(CategoryfromDb);
        }

        [HttpPost]
        public IActionResult Delete(Category obj)
        {
            Category? objFromDb = _db.Categories.Find(obj.Id);

            if (objFromDb == null)
            {
                TempData["error"] = "Category not found";
                return RedirectToAction("Index");
            }

            try
            {
                _db.Categories.Remove(objFromDb);
                _db.SaveChanges();

                TempData["success"] = "Category deleted successfully";
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["error"] = "Something went wrong";
                return View(obj);
            }
        }
    }
}