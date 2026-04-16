using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WomanCoreShop.Servises;
using WomanCoreShop.Models;

namespace WomanCoreShop.Controllers
{
    
    public class AdminProductController : Controller
    {

        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public AdminProductController(ICategoryService categoryService, IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
      
       }

        public async Task<ActionResult> ProductsList()
        {
            ViewBag.ActiveLink = "products";
            var products = await _productService.GetAllAsync();
            return View(products);
        }

        // GET: AdminProductController
        [HttpGet]
        public async Task<ActionResult> AddProduct()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> AddProduct(ProductEntity product)
        {
            if (!ModelState.IsValid)
                return View(product);

            await _productService.AddAsync(product);
            return RedirectToAction(nameof(Index));
        }

        // GET: AdminProductController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AdminProductController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminProductController/Create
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

        // GET: AdminProductController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AdminProductController/Edit/5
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

        // GET: AdminProductController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AdminProductController/Delete/5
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


        [HttpGet("api/products")]
        public async Task<IActionResult> GetProductsApi()
        {
            var products = await _productService.GetAllAsync();

            var result = products.Select(p => new
            {
                id = p.Id,
                name = p.Name,
                article = p.Article,

                price = p.Price,
                salePrice = p.SalePrice,

                active = p.Visible,
                isNew = p.IsNew,
                isTop = p.IsTop,

                categoryId = p.CategoryId,

                photos = p.Images ?? new List<string>(),

                colorName = p.Variants.FirstOrDefault()?.Color?.name ?? "",
                colorHex = p.Variants.FirstOrDefault()?.Color?.code ?? "",

                sizes = p.SizeCounts.Select(s => new
                {
                    size = s.Size.ToString(),
                    stock = s.Count
                })
            });

            return Json(result);
        }

        [HttpDelete("api/products/{id}")]
        public async Task<IActionResult> DeleteProductApi(Guid id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            await _productService.DeleteAsync(id);

            return Ok();
        }
    }
}
