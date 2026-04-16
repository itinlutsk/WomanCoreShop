namespace WomanCoreShop.Models
{
    public class ProductDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Article { get; set; }

        public decimal Price { get; set; }

        public decimal? SalePrice { get; set; }

        public bool Active { get; set; }

        public bool IsNew { get; set; }

        public bool IsTop { get; set; }

        public Guid CategoryId { get; set; }

        public List<string> Photos { get; set; }

        public string ColorName { get; set; }

        public string ColorHex { get; set; }

        public List<SizeDto> Sizes { get; set; }
    }

    public class SizeDto
    {
        public string Size { get; set; }

        public int Stock { get; set; }
    }
}