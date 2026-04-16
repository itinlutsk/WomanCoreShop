using System.Text.Json.Serialization;

namespace WomanCoreShop.Models
{


    public enum Size
    {
        XS,
        S,
        M,
        L,
        XL,
        XXL
    }

    public class ProductColor
    {
        [JsonPropertyName("name")]
        public string name { get; set; } = string.Empty;
        [JsonPropertyName("code")]
        public string code { get; set; } = string.Empty;
    }

    public class SizeCount
        {
        [JsonPropertyName("size")]
        public Size Size{ get; set; }   // 👈 ключове поле
        [JsonPropertyName("count")]
        public int Count { get; set; }
        }

        public class ProductVariant
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("color")]
        public ProductColor Color { get; set; }
    }

    public class ProductEntity
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("categoryId")]
        public Guid CategoryId { get; set; }

        [JsonPropertyName("categoryName")]
        public string CategoryName { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("article")]
        public string Article { get; set; }

        [JsonPropertyName("visible")]
        public bool Visible { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("support")]
        public string Support { get; set; }

        // Ціни
        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("salePrice")]
        public decimal? SalePrice { get; set; }

        // Лейбли
        [JsonPropertyName("isNew")]
        public bool IsNew { get; set; }

        [JsonPropertyName("isTop")]
        public bool IsTop { get; set; }

        // Розміри
        [JsonPropertyName("sizes")]
        public List<SizeCount> SizeCounts { get; set; } = new();

        // Картинки
        [JsonPropertyName("images")]
        public List<string> Images { get; set; } = new();

        // 🔥 Варіанти (тільки Id + Color)
        [JsonPropertyName("variants")]
        public List<ProductVariant> Variants { get; set; } = new();
    }

}
