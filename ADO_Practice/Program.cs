using ADO_Practice.DBContexts;
using EF_Practice.BusinessEntity;
using EF_Practice.Models;
using EF_Practice.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

Console.WriteLine("Hello World");

ServiceCollection serRegistry = new ServiceCollection();


serRegistry
    .AddDbContext<AppDbContext>(options => options.UseSqlServer(@"server=G7CR;database=efpracdb;Integrated Security=True;Trust Server Certificate=True;Multi Subnet Failover=False"))
    .AddScoped<IRepository<ProductDTO, int>, ProductRepository>();


IServiceProvider provider = serRegistry.BuildServiceProvider();

var efRepo = provider.GetRequiredService<IRepository<ProductDTO, int>>();

Console.WriteLine(AddProduct(efRepo));

static bool AddProduct(IRepository<ProductDTO, int> efRepo)
{
    var p = new ProductDTO { Name = "something", Price = 12000, Description = "Somthing new"};
    var res = efRepo.Add(p);
    return res;
}


