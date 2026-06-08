using Microsoft.AspNetCore.Mvc;
using ProductCRUD.Models;
using ProductCRUD.Services;

namespace ProductCRUD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductsController(ProductService service)
        {
            _service = service;
        }

        // ────────────────────────────────────────────────────────
        // GET /api/products               → të gjithë produktet
        // GET /api/products?search=laptop → kërkim
        // GET /api/products?category=Elektronikë → filtrim
        // ────────────────────────────────────────────────────────
        [HttpGet]
        [ProducesResponseType(typeof(List<Product>), 200)]
        public IActionResult GetAll([FromQuery] string? search, [FromQuery] string? category)
        {
            List<Product> result;

            if (!string.IsNullOrWhiteSpace(search))
                result = _service.Search(search);
            else if (!string.IsNullOrWhiteSpace(category))
                result = _service.GetByCategory(category);
            else
                result = _service.GetAll();

            return Ok(new { success = true, count = result.Count, data = result });
        }

        // ────────────────────────────────────────────────────────
        // GET /api/products/{id}          → një produkt
        // ────────────────────────────────────────────────────────
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Product), 200)]
        [ProducesResponseType(404)]
        public IActionResult GetById(int id)
        {
            var product = _service.GetById(id);
            if (product is null)
                return NotFound(new { success = false, message = $"Produkti me ID {id} nuk u gjet." });

            return Ok(new { success = true, data = product });
        }

        // ────────────────────────────────────────────────────────
        // POST /api/products              → krijo produkt të ri
        // ────────────────────────────────────────────────────────
        [HttpPost]
        [ProducesResponseType(typeof(Product), 201)]
        [ProducesResponseType(400)]
        public IActionResult Create([FromBody] CreateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { success = false, message = "Emri i produktit është i detyrueshëm." });

            if (dto.Price < 0)
                return BadRequest(new { success = false, message = "Çmimi nuk mund të jetë negativ." });

            if (dto.Stock < 0)
                return BadRequest(new { success = false, message = "Stoku nuk mund të jetë negativ." });

            var product = _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = product.Id },
                new { success = true, message = "Produkti u krijua me sukses.", data = product });
        }

        // ────────────────────────────────────────────────────────
        // PUT /api/products/{id}          → përditëso produkt
        // ────────────────────────────────────────────────────────
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Product), 200)]
        [ProducesResponseType(404)]
        public IActionResult Update(int id, [FromBody] UpdateProductDto dto)
        {
            if (dto.Price < 0)
                return BadRequest(new { success = false, message = "Çmimi nuk mund të jetë negativ." });

            var product = _service.Update(id, dto);
            if (product is null)
                return NotFound(new { success = false, message = $"Produkti me ID {id} nuk u gjet." });

            return Ok(new { success = true, message = "Produkti u përditësua me sukses.", data = product });
        }

        // ────────────────────────────────────────────────────────
        // DELETE /api/products/{id}       → fshi produkt
        // ────────────────────────────────────────────────────────
        [HttpDelete("{id:int}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);
            if (!deleted)
                return NotFound(new { success = false, message = $"Produkti me ID {id} nuk u gjet." });

            return Ok(new { success = true, message = $"Produkti me ID {id} u fshi me sukses." });
        }
    }
}
