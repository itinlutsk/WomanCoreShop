using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WomanCoreShop.Servises;

namespace WomanCoreShop.Controllers
{
    public class AdminController : Controller
    {

        private readonly ICategoryService _categoryService;
        
        public AdminController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
           
        }

        // GET: AdminController
        public async Task<ActionResult> Index()
        {
            ViewBag.ActiveLink = "home";

            var categories = await _categoryService.GetAllAsync();
            ViewBag.CategoriesCount = categories.Count;

            return View();
        }

        // GET: AdminController
        public ActionResult Banner()
        {
            ViewBag.ActiveLink = "banners";
            return View();
        }

        // GET: AdminController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AdminController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AdminController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AdminController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AdminController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AdminController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
