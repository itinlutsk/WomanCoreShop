using Microsoft.AspNetCore.Mvc;
using WomanCoreShop.Servises;

namespace WomanCoreShop.Controllers
{
    public class CatalogController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CatalogController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ActiveLink = 2; // Категорії

            var categories = await _categoryService.GetAllAsync();

            var randomCategories = categories
                .Where(x => x.Visible)
                .OrderBy(x => Guid.NewGuid())             
                .ToList();

            
            return View(randomCategories);
        }
    }
}
