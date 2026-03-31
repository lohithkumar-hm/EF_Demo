namespace EF_Practice.BusinessEntity
{
    public class ProductDTO
    {
        public ProductDTO()
        {

        }
        public ProductDTO(int id, string name, decimal price, string description)
        {
            Id = id;
            Name = name;
            Price = price;
            Description = description;
            //CategoryId = categoryId;
        }


        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;

        //public int CategoryId { get; set; }


        public override bool Equals(object? obj)
        {
            ArgumentNullException.ThrowIfNull(obj);

            if(obj is ProductDTO p)
            {
                return this.Id.Equals(p.Id);
            }
            else
            {
                throw new ArgumentException($"{nameof(obj)} is not type of {nameof(ProductDTO)}");
            }
        }

        public override int GetHashCode()
        {
            const int seed = 78;
            return this.Id.GetHashCode() * seed;
        }

        public override string ToString()
        {
            return $"Id : {this.Id}\tName : {this.Name}\tPrice : {this.Price}\tDescriptoin : {this.Description}";
        }
    }


   
}
