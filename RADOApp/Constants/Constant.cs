namespace RADOApp.Constants
{
    public static class Constant
    {
        public const string CONNECTION_STRING = "server=G7CR;database=efpracdb;Integrated Security=True;Trust Server Certificate=True;Multi Subnet Failover=False";

        public const string FETCH_ALL_PRODUCT_QUERY = "select product_id as ID, product_name as NAME, price as PRICE, description as DESCRIPTION, CategoryId as CATEGORY from products";

        public const string FETCH_QUERY = "select product_id as ID, product_name as NAME, price as PRICE, product_description as DESCRIPTION from products where productid=@id";

        public const string ADD_PRODUCT_QUERY = "insert into products(productname,productid,price,product_description) values(@name,@id,@price,@desc)";

    }
}
