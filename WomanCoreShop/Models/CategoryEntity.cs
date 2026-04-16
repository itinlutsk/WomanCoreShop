using System.Text.Json.Serialization;

namespace WomanCoreShop.Models
{
    public class CategoryEntity
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("visible")]
        public bool Visible { get; set; }

        [JsonPropertyName("image")]
        public string Image { get; set; }
    }

}