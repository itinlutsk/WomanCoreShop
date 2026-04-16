using Microsoft.AspNetCore.Mvc;
using WomanCoreShop.Models;
using WomanCoreShop.Servises;

namespace WomanCoreShop.Controllers
{
    public class AdminCategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _env;

        public AdminCategoryController(ICategoryService categoryService, IWebHostEnvironment env)
        {
            _categoryService = categoryService;
            _env = env;
        }

        public async Task<IActionResult> IndexAsync()
        {
            ViewBag.ActiveLink = "categories";

            var listCategories = await _categoryService.GetAllAsync();
            
            return View(listCategories);
            
        }

      
        
        

        /* =========================
           GET ALL
        ========================= */
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryService.GetAllAsync();
            return Json(categories);
        }

        /* =========================
           CREATE
        ========================= */
        [HttpPost]
        public async Task<IActionResult> Create(IFormFile image, string name, bool visible)
        {
            var category = new CategoryEntity
            {
                Id = Guid.NewGuid(),
                Name = name,
                Visible = visible
            };

            if (image != null)
            {
                category.Image = await SaveFile(image);
            }

            await _categoryService.AddAsync(category);

            return Ok(category);
        }

        /* =========================
           UPDATE
        ========================= */
        [HttpPost]
        public async Task<IActionResult> Update(IFormFile image, string name, bool visible, Guid id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            category.Name = name;
            category.Visible = visible;

            if (image != null)
            {
                // delete old file (optional)
                if (!string.IsNullOrEmpty(category.Image))
                {
                    DeleteFile(category.Image);
                }

                category.Image = await SaveFile(image);
            }

            await _categoryService.UpdateAsync(category);

            return Ok(category);
        }

        /* =========================
           DELETE
        ========================= */
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            if (!string.IsNullOrEmpty(category.Image))
            {
                DeleteFile(category.Image);
            }

            await _categoryService.DeleteAsync(id);

            return Ok();
        }

        /* =========================
           FILE SAVE
        ========================= */
        private async Task<string> SaveFile(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images/categories");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/images/categories/{fileName}";
        }

        /* =========================
           FILE DELETE
        ========================= */
        private void DeleteFile(string path)
        {
            try
            {
                var fullPath = Path.Combine(_env.WebRootPath, path.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }
            catch
            {
                // ignore
            }
        }
    }
}

