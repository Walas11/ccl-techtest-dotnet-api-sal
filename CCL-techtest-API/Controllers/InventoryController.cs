using CCL.Infraestructure.DB.Context;
using CCL.Infraestructure.DB.Entities.Producto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CCL_techtest_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly ILogger<InventoryController> _logger;
        private readonly CCLContext _context;

        public InventoryController(ILogger<InventoryController> logger, CCLContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Producto.ToList());
        }

        [HttpPost("create")]
        public IActionResult Create([FromBody] ProductoEntity product)
        {
            _context.Producto.Add(product);
            _context.SaveChanges();
            return Ok(product);
        }

        [HttpPatch("{id}/quantity")]
        public IActionResult Update(int id, [FromBody] int quantityChange)
        {
            var product = _context.Producto.Find(id);
            if (product == null) return NotFound();

            product.Quantity = quantityChange;
            _context.SaveChanges();
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _context.Producto.Find(id);
            if (product == null) return NotFound();

            _context.Producto.Remove(product);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
