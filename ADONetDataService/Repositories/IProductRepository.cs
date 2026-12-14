using System.Data;
using ADONetDataService.Models;
    public interface IProductRepository
    {
        IEnumerable<Product> GetAllProducts();

        Product? GetProductById(int id);

        void AddProduct(Product product);

        void UpdateProduct(Product product);

        void DeleteProduct(int id);

        DataSet GetProductsDataSet();

        bool PlaceOrder(int productId, int quantity);
    }
