using ADONetDataService.Models;
using Microsoft.Data.SqlClient;
using System.Data;
    public class ProductRepository : IProductRepository
    {
    private readonly string _connectionString = string.Empty;

    public ProductRepository(IConfiguration configuration)
        {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
?? throw new InvalidOperationException("Connection string not found.");

    }
    public IEnumerable<Product> GetAllProducts()
        {
            List<Product> products = new();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Products";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                conn.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductId =
                            Convert.ToInt32(reader["ProductId"]),

                        ProductName =
                            reader["ProductName"].ToString() ?? string.Empty,

                        Price =
                            Convert.ToDecimal(reader["Price"]),

                        Stock =
                            Convert.ToInt32(reader["Stock"])
                    });
                }
            }

            return products;
        }
        public Product? GetProductById(int id)
        {
            Product? product = null;

            using (SqlConnection conn =
                new SqlConnection(_connectionString))
            {
                string query =
                    "SELECT * FROM Products WHERE ProductId=@Id";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    product = new Product
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        ProductName = Convert.ToString(reader["ProductName"]) ?? string.Empty,
                        Price = Convert.ToDecimal(reader["Price"]),
                        Stock = Convert.ToInt32(reader["Stock"])
                    };
                }
            }

            return product;
        }
        public void AddProduct(Product product)
        {
            using (SqlConnection conn =
                new SqlConnection(_connectionString))
            {
                string query =
                @"INSERT INTO Products
        (ProductName,Price,Stock)
        VALUES(@Name,@Price,@Stock)";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@Name",
                    product.ProductName);

                cmd.Parameters.AddWithValue(
                    "@Price",
                    product.Price);

                cmd.Parameters.AddWithValue(
                    "@Stock",
                    product.Stock);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateProduct(Product product)
        {
            using (SqlConnection conn =
                new SqlConnection(_connectionString))
            {
                string query =
                @"UPDATE Products
          SET ProductName=@Name,
              Price=@Price,
              Stock=@Stock
          WHERE ProductId=@Id";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id",
                                            product.ProductId);

                cmd.Parameters.AddWithValue("@Name",
                                            product.ProductName);

                cmd.Parameters.AddWithValue("@Price",
                                            product.Price);

                cmd.Parameters.AddWithValue("@Stock",
                                            product.Stock);

                conn.Open();

                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteProduct(int id)
        {
            using (SqlConnection conn =
                new SqlConnection(_connectionString))
            {
                string query =
                    "DELETE FROM Products WHERE ProductId=@Id";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();

                cmd.ExecuteNonQuery();
            }
        }
        public DataSet GetProductsDataSet()
        {
            DataSet ds = new();

            using (SqlConnection conn =
                new SqlConnection(_connectionString))
            {
                string query =
                    "SELECT * FROM Products";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, conn);

                adapter.Fill(ds, "Products");
            }

            return ds;
        }
        public bool PlaceOrder(
        int productId,
        int quantity)
        {
            using (SqlConnection conn =
                new SqlConnection(_connectionString))
            {
                conn.Open();

                SqlTransaction transaction =
                    conn.BeginTransaction();

                try
                {
                    string orderSql =
                    @"INSERT INTO Orders
            (ProductId,Quantity)
            VALUES
            (@ProductId,@Quantity)";

                    SqlCommand orderCmd =
                        new SqlCommand(
                            orderSql,
                            conn,
                            transaction);

                    orderCmd.Parameters.AddWithValue(
                        "@ProductId",
                        productId);

                    orderCmd.Parameters.AddWithValue(
                        "@Quantity",
                        quantity);

                    orderCmd.ExecuteNonQuery();

                    string stockSql =
                    @"UPDATE Products
            SET Stock = Stock - @Quantity
            WHERE ProductId=@ProductId";

                    SqlCommand stockCmd =
                        new SqlCommand(
                            stockSql,
                            conn,
                            transaction);

                    stockCmd.Parameters.AddWithValue(
                        "@Quantity",
                        quantity);

                    stockCmd.Parameters.AddWithValue(
                        "@ProductId",
                        productId);

                    stockCmd.ExecuteNonQuery();

                    transaction.Commit();

                    return true;
                }
                catch
                {
                    transaction.Rollback();

                    return false;
                }
            }
        }
    }





