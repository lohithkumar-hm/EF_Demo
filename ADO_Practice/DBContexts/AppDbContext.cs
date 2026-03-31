using EF_Practice.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ADO_Practice.DBContexts
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    //public class AppDbContext : DbContext
    {
        public DbSet<Product> Products{ get; set; }
        public DbSet<Category> Categories { get; set; }


        // Comment after database creation : 
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer(@"server=G7CR;database=efpracdb;Integrated Security=True;Trust Server Certificate=True;Multi Subnet Failover=False");
        //}



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            EntityTypeBuilder<Product> productBuilder = modelBuilder.Entity<Product>();

            productBuilder
                .ToTable("products")
                .HasKey(p => p.Id);

            productBuilder
                .Property<int>(p => p.Id)
                .HasColumnName("product_id")
                .HasColumnType("int")
                .ValueGeneratedOnAdd()
                .UseIdentityColumn(100, 1)
                .IsRequired();

            productBuilder
                .Property<string>(p => p.Name)
                .HasColumnName("product_name")
                .HasColumnType("varchar(50)")
                .IsRequired();

            productBuilder
                .Property<decimal>(p => p.Price)
                .HasColumnName("price")
                .HasColumnType("decimal(18, 2)");

            productBuilder
                .Property<string>(p => p.Description)
                .HasColumnName("description")
                .HasColumnType("varchar(max)");


            EntityTypeBuilder<Category> categoryBuilder = modelBuilder.Entity<Category>();

            categoryBuilder
                .ToTable("category")
                .HasKey(c => c.Id);

            categoryBuilder
                .Property<int>(c => c.Id)
                .HasColumnName("category_id")
                .HasColumnType("int")
                .ValueGeneratedOnAdd()
                .UseIdentityColumn(1, 1)
                .IsRequired();

            categoryBuilder
                 .Property<string>(c => c.Name)
                 .HasColumnName("category_name")
                 .HasColumnType("varchar(50)");


            productBuilder
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);



            /*
            categoryBuilder
                .HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId);

            */

        }
    }
}
