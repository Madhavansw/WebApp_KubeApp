
using Microsoft.AspNetCore.Mvc;
using WebApp.KubeApp.Models;

namespace WebApp.KubeApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private static readonly List<Product> products = new()
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 55000,
                Description = "Dell Laptop"
            },
            new Product
            {
                Id = 2,
                Name = "Mobile",
                Price = 25000,
                Description = "Samsung Mobile"
            }
        };

        // GET: api/products
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(products);
        }

        // GET: api/products/1
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);

            if (product == null)
                return NotFound($"Product with ID {id} not found.");

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public IActionResult Create(Product product)
        {
            product.Id = products.Count == 0
                ? 1
                : products.Max(x => x.Id) + 1;

            products.Add(product);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                product);
        }

        // PUT: api/products/1
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Product updatedProduct)
        {
            var product = products.FirstOrDefault(x => x.Id == id);

            if (product == null)
                return NotFound($"Product with ID {id} not found.");

            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;

            return Ok(product);
        }

        // DELETE: api/products/1
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);

            if (product == null)
                return NotFound($"Product with ID {id} not found.");

            products.Remove(product);

            return NoContent();
        }
    }
}
