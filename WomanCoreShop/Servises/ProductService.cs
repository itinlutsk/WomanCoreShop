using System.Text.Json;
using WomanCoreShop.Models;

namespace WomanCoreShop.Servises
{
    public class ProductService : IProductService
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public ProductService(IWebHostEnvironment env)
        {
            _filePath = Path.Combine(env.ContentRootPath, "Data", "products.json");

            if (!File.Exists(_filePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
                File.WriteAllText(_filePath, "[]");
            }
        }

        public async Task<List<ProductEntity>> GetAllAsync()
        {
            await _lock.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);

                return JsonSerializer.Deserialize<List<ProductEntity>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<ProductEntity>();
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<ProductEntity?> GetByIdAsync(Guid id)
        {
            var products = await GetAllAsync();
            return products.FirstOrDefault(x => x.Id == id);
        }

        public async Task AddAsync(ProductEntity product)
        {
            await _lock.WaitAsync();
            try
            {
                var products = await GetAllInternal();

                product.Id = Guid.NewGuid();

                // 🔥 нормалізація
                product.Images ??= new List<string>();
                product.SizeCounts ??= new List<SizeCount>();
                product.Variants ??= new List<ProductVariant>();

                // 🔥 прибрати дублікати варіантів (по Id)
                product.Variants = product.Variants
                    .GroupBy(v => v.Id)
                    .Select(g => g.First())
                    .ToList();

                products.Add(product);

                await SaveInternal(products);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task UpdateAsync(ProductEntity product)
        {
            await _lock.WaitAsync();
            try
            {
                var products = await GetAllInternal();

                var existing = products.FirstOrDefault(x => x.Id == product.Id);
                if (existing == null)
                    throw new Exception("Product not found");

                // 🔥 повне оновлення
                existing.Name = product.Name;
                existing.Article = product.Article;
                existing.Visible = product.Visible;

                existing.CategoryId = product.CategoryId;
                existing.CategoryName = product.CategoryName;

                existing.Color = product.Color;
                existing.Description = product.Description;
                existing.Support = product.Support;

                // ціни
                existing.Price = product.Price;
                existing.SalePrice = product.SalePrice;

                // лейбли
                existing.IsNew = product.IsNew;
                existing.IsTop = product.IsTop;

                // списки (з перевіркою)
                existing.Images = product.Images ?? new List<string>();
                existing.SizeCounts = product.SizeCounts ?? new List<SizeCount>();

                // 🔥 варіанти (унікальні)
                existing.Variants = (product.Variants ?? new List<ProductVariant>())
                    .GroupBy(v => v.Id)
                    .Select(g => g.First())
                    .ToList();

                await SaveInternal(products);
            }
            finally
            {
                _lock.Release();
            }
        }
        public async Task DeleteAsync(Guid id)
        {
            await _lock.WaitAsync();
            try
            {
                var products = await GetAllInternal();

                var item = products.FirstOrDefault(x => x.Id == id);
                if (item != null)
                    products.Remove(item);

                await SaveInternal(products);
            }
            finally
            {
                _lock.Release();
            }
        }

        // 🔒 внутрішні методи без lock
        private async Task<List<ProductEntity>> GetAllInternal()
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<ProductEntity>>(json) ?? new List<ProductEntity>();
        }

        private async Task SaveInternal(List<ProductEntity> products)
        {
            var json = JsonSerializer.Serialize(products, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(_filePath, json);
        }
    }
}
