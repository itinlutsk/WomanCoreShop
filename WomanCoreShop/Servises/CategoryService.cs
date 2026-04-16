using System.Text.Json;
using WomanCoreShop.Models;
using WomanCoreShop.Servises;


namespace WomanCoreShop.Servises
{
    public class CategoryService : ICategoryService
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public CategoryService(IWebHostEnvironment env)
        {
            _filePath = Path.Combine(env.ContentRootPath, "Data", "categories.json");

            if (!File.Exists(_filePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
                File.WriteAllText(_filePath, "[]");
            }
        }
        
        public async Task<List<CategoryEntity>> GetAllAsync()
        {
            await _lock.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);

                return JsonSerializer.Deserialize<List<CategoryEntity>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<CategoryEntity>();
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<CategoryEntity?> GetByIdAsync(Guid id)
        {
            var categories = await GetAllAsync();
            return categories.FirstOrDefault(x => x.Id == id);
        }

        public async Task AddAsync(CategoryEntity category)
        {
            await _lock.WaitAsync();
            try
            {
                var categories = await GetAllInternal();

                category.Id = Guid.NewGuid();
                categories.Add(category);

                await SaveInternal(categories);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task UpdateAsync(CategoryEntity category)
        {
            await _lock.WaitAsync();
            try
            {
                var categories = await GetAllInternal();

                var existing = categories.FirstOrDefault(x => x.Id == category.Id);
                if (existing == null)
                    throw new Exception("Category not found");

                existing.Name = category.Name;
                existing.Visible = category.Visible;
                existing.Image = category.Image;

                await SaveInternal(categories);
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
                var categories = await GetAllInternal();

                var item = categories.FirstOrDefault(x => x.Id == id);
                if (item != null)
                    categories.Remove(item);

                await SaveInternal(categories);
            }
            finally
            {
                _lock.Release();
            }
        }

        // 🔒 внутрішні методи без lock
        private async Task<List<CategoryEntity>> GetAllInternal()
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<CategoryEntity>>(json) ?? new List<CategoryEntity>();
        }

        private async Task SaveInternal(List<CategoryEntity> categories)
        {
            var json = JsonSerializer.Serialize(categories, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(_filePath, json);
        }
    }

}