using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WomanCoreShop.Models;
using WomanCoreShop.Servises;

namespace WomanCoreShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategoryService _categoryService;

        public HomeController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ActiveLink = 1; // Головна

            var categories = await _categoryService.GetAllAsync();

            var randomCategories = categories
                .Where(x => x.Visible)
                .OrderBy(x => Guid.NewGuid())
                .Take(6)
                .ToList();

            ViewBag.Categories = randomCategories;
            Console.WriteLine("Random Categories:");
            foreach (var category in randomCategories)
            {
                Console.WriteLine($"- {category.Name}");
            }

            return View();
        }


       
        public IActionResult Contacts()
        {
            ViewBag.ActiveLink = 4; // Контакти
            return View();
        }

        public IActionResult Privacy()
        {
            ViewBag.ActiveLink = 4; // Контакти
            return View();
        }

        public IActionResult Test()
        {
            ViewBag.ActiveLink = 4; // Контакти
            return View();
        }
        public IActionResult Offer()
        {
            ViewBag.ActiveLink = 4; // Контакти
            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
