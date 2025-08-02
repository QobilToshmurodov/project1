using Microsoft.AspNetCore.Mvc;
using Project1.Models;
using Project1.Services;
using Project1.Servises;

namespace Project1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : Controller
    {
        private readonly ProductsService _productService;

        public ProductsController(ProductsService productService)
        {
            _productService = productService;
        }

        [HttpGet("all")]
        public async Task<IEnumerable<ProductsModel>> GetAllProducts()
        {
            return await _productService.GetAllProducts();
        }

        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] ProductsModel products)
        {
            var createdproduct = await _productService.CreateProduct(products);
            var routeValue = new { id = createdproduct.Id };
            return CreatedAtRoute(routeValue, createdproduct);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ProductsModel products)
        {
            var updatedproduct = await _productService.UpdateProduct(id, products);
            return Ok(updatedproduct);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteProduct(id);
            return Ok("Product deleted");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetProductById(id);

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }
    }
}
