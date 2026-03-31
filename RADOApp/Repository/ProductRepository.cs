using RADOApp.Models;
using Microsoft.Data.SqlClient;
using static RADOApp.Constants.Constant;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
namespace RADOApp.Repository
{
    public class ProductRepository : IRepository<ProductDTO, int>
    {

        public bool Add(ProductDTO data)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public ProductDTO? Get(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ProductDTO>? GetAll()
        {
            SqlConnection? connection = null;
            SqlCommand? cmd = null;
            SqlDataReader? reader = null;

            List<ProductDTO>? products = null;

            try
            {
                connection = new(CONNECTION_STRING);
                cmd = connection?.CreateCommand();
                cmd.CommandText = FETCH_ALL_PRODUCT_QUERY;

                connection?.Open();
                reader = cmd.ExecuteReader();

                if (reader != null && reader.HasRows)
                {
                    products = [];
                    while (reader.Read())
                    {
                        ProductDTO p = new ProductDTO(
                            id: (int)reader["ID"],
                            name: (string)reader["NAME"],
                            price: (decimal)reader["PRICE"],
                            description: (string)reader["DESCRIPTION"],
                            categoryId: (int)reader["CATEGORY"]
                            );

                        products.Add(p);
                    }
                    reader.Close();
                }
            }
            catch
            {
                throw;
            }

            finally
            {
                connection?.Close();
            }
            return products;
        }

        public bool Update(int id, ProductDTO data)
        {
            throw new NotImplementedException();
        }
    }
}
