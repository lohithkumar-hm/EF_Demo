using RADOApp.Models;
using RADOApp.Repository;

Console.WriteLine("Hello, World!");


IRepository<ProductDTO, int> products = new ProductRepository();
var prod = products.GetAll();
foreach (var item in prod)
{
    Console.WriteLine($"Id : {item.Id}\tName: {item.Name}\tPrice : {item.Price}\tDescription : {item.Description}\tCategory : {item.CategoryId}");
}