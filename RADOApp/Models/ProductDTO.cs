namespace RADOApp.Models
{
    public class ProductDTO
    {
        public ProductDTO()
        {
        }

        public ProductDTO(int id, string name, decimal price, string description, int categoryId)
        {
            Id = id;
            Name = name;
            Price = price;
            Description = description;
            CategoryId = categoryId;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
    }
}
