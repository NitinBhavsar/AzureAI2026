
using Microsoft.AspNetCore.Mvc;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new[]
            {
                new { Id = 101, Name = "ACM101", Price = 555000 },
                new { Id = 102, Name = "AVAYAMobile", Price = 425000 },
                new { Id = 103, Name = "AVAYARouter201", Price = 31500 }
            };

            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            return Ok(new
            {
                Id = id,
                Name = "ACM101",
                Price = 55000
            });
        }
    }
}
