using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClassicModelsAPI.Data;
using ClassicModelsAPI.Models;

namespace ClassicModelsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductLinesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductLinesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductLine>>> GetAll()
        {
            return await _context.ProductLines.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<ProductLine>> Create(ProductLine item)
        {
            _context.ProductLines.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut]
        public async Task<IActionResult> Update(ProductLine item)
        {
            _context.ProductLines.Update(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var item = await _context.ProductLines.FindAsync(id);
            if (item == null) return NotFound();

            _context.ProductLines.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}