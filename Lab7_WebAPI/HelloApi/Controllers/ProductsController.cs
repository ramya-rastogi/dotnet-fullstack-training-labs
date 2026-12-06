using Microsoft.AspNetCore.Mvc;
using HelloApi.Models;

namespace HelloApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 50000 },
            new Product { Id = 2, Name = "Mouse", Price = 500 },
            new Product { Id = 3, Name = "Keyboard", Price = 1500 }
        };

        // GET: api/products
        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(products);
        }

        // POST: api/products
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            product.Id = products.Count + 1;

            products.Add(product);

            return Ok(product);
        }
    }
}