using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConsultorioDentalAPI.Data;
using ConsultorioDentalAPI.Models;

namespace ConsultorioDentalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DentistasController : ControllerBase
    {
        private readonly ConsultorioContext _context;

        public DentistasController(ConsultorioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dentista>>> GetDentistas()
        {
            return await _context.Dentistas.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Dentista>> GetDentista(int id)
        {
            var dentista = await _context.Dentistas.FindAsync(id);
            if (dentista == null) return NotFound();
            return dentista;
        }

        [HttpPost]
        public async Task<ActionResult<Dentista>> PostDentista(Dentista dentista)
        {
            _context.Dentistas.Add(dentista);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDentista), new { id = dentista.DentistaID }, dentista);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutDentista(int id, Dentista dentista)
        {
            if (id != dentista.DentistaID) return BadRequest();
            _context.Entry(dentista).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDentista(int id)
        {
            var dentista = await _context.Dentistas.FindAsync(id);
            if (dentista == null) return NotFound();
            _context.Dentistas.Remove(dentista);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
