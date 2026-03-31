using Microsoft.AspNetCore.Mvc;
using ProductInventory.Domain.Entities;
using ProductInventory.Services.Interface;
using ProductInventory.WebAPI.Filters;

namespace ProductInventory.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ServiceFilter(typeof(SimpleLogFilter))]

    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;


        public ProductsController(IProductService service)
        {
            _service = service;
        }


        [HttpGet]
        [ServiceFilter(typeof(SimpleLogFilter))]
        public IActionResult Get() => Ok(_service.GetProducts());


        [HttpPost]
        [ServiceFilter(typeof(ProductValidationFilter))]
        public IActionResult Create(Product product)
        {
            _service.Create(product);
            return Ok();
        }


        [HttpPut]
        [ServiceFilter(typeof(ProductValidationFilter))]
        public IActionResult Update(Product product)
        {
            _service.Update(product);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
    }
}
