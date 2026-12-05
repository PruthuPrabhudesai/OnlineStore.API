using Microsoft.AspNetCore.Mvc;

namespace OnlineStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdCrudOpController : ControllerBase
    {
        private static readonly List<Product> Products = new();

        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<Product>();

            for (var i = 0; i < Products.Count; i++)
            {
                products.Add(Products[i]);
            }

            return Ok(products);
        }

        [HttpPost]
        public IActionResult AddProduct([FromBody] Product product)
        {
            Products.Add(product);
            return Ok(product);
        }

        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }
    }
}
