namespace EF_Practice.Models
{
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;

        public int? CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
