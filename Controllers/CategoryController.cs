using Microsoft.AspNetCore.Mvc;
using ProductCategoryCRUD.Models;   

namespace ProductCategoryCRUD.Controllers
{
    public class CategoryController : Controller
    {
        private static List<Category> categories = new List<Category>()
        {
            new Category(){CategoryID=1,CategoryName="Laptop"},
            new Category(){CategoryID=2,CategoryName="Smartphone"},
        };
        public IActionResult Index()
        {
            return View(categories);
        }
        public IActionResult Create()
        {
            return View();

        }
        //HTTP Post 
        [HttpPost]
        public IActionResult  Create (Category category)
        {
            if (ModelState.IsValid)
            {
                categories.Add(category);
            }
            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryID == id);
            if (category == null)
            {
                return NotFound(); // Trả về lỗi 404 nếu không tìm thấy
            }
            return View(category);
        }
        public IActionResult Edit(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryID == id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                var existingCategory = categories.FirstOrDefault(c => c.CategoryID == category.CategoryID);
                if (existingCategory != null)
                {
                    existingCategory.CategoryName = category.CategoryName;
                }
                return RedirectToAction("Index");
            }
            return View(category);
        }

        public IActionResult Delete(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryID == id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = categories.FirstOrDefault(c => c.CategoryID == id);
            if (category != null)
            {
                categories.Remove(category);
            }
            return RedirectToAction("Index");
        }

    }
}
