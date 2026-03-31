using ADO_Practice.DBContexts;
using EF_Practice.BusinessEntity;
using EF_Practice.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EF_Practice.Repository
{
    public class ProductRepository : IRepository<ProductDTO, int>
    {

        private readonly AppDbContext db;

        public ProductRepository(AppDbContext db)
        {
            this.db = db;
        }
        public bool Add(ProductDTO data)
        {
            try
            {
                var all = db.Products;
                var entity = new Product { Name = data.Name, Price = data.Price, Description = data.Description };
                all.Add(entity);
                var res = db.SaveChanges();
                return res > 0;

            }
            catch
            {
                throw;
            }
        }

        public bool Delete(int id)
        {
            try
            {


                var all = db.Products;
                var found = all.Find(id);
                if (found != null)
                {
                    all.Remove(found);
                    var res = db.SaveChanges();
                    return res > 0;
                }
                else
                {
                    throw new Exception($"Product with ID {id} Not Found!");
                }
            }
            catch
            {
                throw;
            }
        }

        public ProductDTO? Get(int id)
        {
            try
            {
                var entity = db.Products.Find(id);
                return entity != null? new() { Name = entity.Name, Price = entity.Price, Description = entity.Description } : throw new Exception($"Product with ID {id} Not Found!");
            }
            catch
            {
                throw;
            }
        }

        public IEnumerable<ProductDTO>? GetAll()
        {
            var all = db.Products;
            return (IEnumerable<ProductDTO>?)all.ToList();
        }

        public bool Update(int id, ProductDTO data)
        {
            try
            {
                var entity = db.Products.Find(id);
                if (entity != null)
                {
                    entity.Name = data.Name;
                    entity.Price = data.Price;
                    entity.Description = data.Description;


                    db.Products.Update(entity);
                    return db.SaveChanges() > 0;
                }
                else
                {
                    throw new Exception($"product with id: {id} does not exist...");
                }
            }
            catch
            {

                throw;
            }
        }
    }
}
