using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Models;
using ProductCatalog.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProductCatalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]
        public IActionResult Get(string category, decimal? maxPrice)
        {
            return Ok(_service.GetProducts(category ,maxPrice));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _service.GetProduct(id);
            if (product == null) return NotFound();
                return Ok(product);
            
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            _service.Create(product);
            return Ok(product);
        }

        [HttpPut]
        public IActionResult Update(Product product)
        {
            _service.Update(product);
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
    }
}
