using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClassicModelsAPI.Data;
using ClassicModelsAPI.Models;

namespace ClassicModelsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OfficesController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Office>>> GetAll()
        {
            return await _context.Offices.ToListAsync();
        }

    
        [HttpPost]
        public async Task<ActionResult<Office>> Create(Office office)
        {
            _context.Offices.Add(office);
            await _context.SaveChangesAsync();
            return Ok(office);
        }

        
        [HttpPut]
        public async Task<IActionResult> Update(Office office)
        {
            _context.Offices.Update(office);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var office = await _context.Offices.FindAsync(id);

            if (office == null)
                return NotFound();

            _context.Offices.Remove(office);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}