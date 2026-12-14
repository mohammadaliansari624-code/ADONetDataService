using ADONetDataService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using System.Linq;

namespace ADONetDataService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // Add these fields here
        private readonly IProductRepository _repository;
        private readonly IMemoryCache _cache;

        // Add this constructor here
        public ProductsController(
            IProductRepository repository,
            IMemoryCache cache)
        {
            _repository = repository;
            _cache = cache;
        }

        // API methods go below

        [HttpGet]
        public IActionResult GetProducts()
        {
            string cacheKey = "Products";

            if (!_cache.TryGetValue(cacheKey,
                                    out List<Product>? products))
            {
                products = _repository
                           .GetAllProducts()
                           .ToList();

                _cache.Set(cacheKey,
                           products,
                           TimeSpan.FromMinutes(5));
            }

            return Ok(products);
        }
        [HttpGet("dataset")]
        public IActionResult GetDataSet()
        {
            DataSet ds = _repository.GetProductsDataSet();

            var products = ds.Tables["Products"]!
                .AsEnumerable()
                .Select(row => new
                {
                    ProductId = row.Field<int>("ProductId"),
                    ProductName = row.Field<string>("ProductName"),
                    Price = row.Field<decimal>("Price"),
                    Stock = row.Field<int>("Stock")
                });

            return Ok(products);
        }
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = _repository.GetProductById(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }
    }
}
