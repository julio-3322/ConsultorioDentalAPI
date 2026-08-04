using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConsultorioDentalAPI.Data;
using ConsultorioDentalAPI.Models;

namespace ConsultorioDentalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotivosController : ControllerBase
    {
        private readonly ConsultorioContext _context;

        public MotivosController(ConsultorioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Motivo>>> GetMotivos()
        {
            return await _context.Motivos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Motivo>> GetMotivo(int id)
        {
            var motivo = await _context.Motivos.FindAsync(id);
            if (motivo == null) return NotFound();
            return motivo;
        }

        [HttpPost]
        public async Task<ActionResult<Motivo>> PostMotivo(Motivo motivo)
        {
            _context.Motivos.Add(motivo);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMotivo), new { id = motivo.MotivoID }, motivo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMotivo(int id, Motivo motivo)
        {
            if (id != motivo.MotivoID) return BadRequest();
            _context.Entry(motivo).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMotivo(int id)
        {
            var motivo = await _context.Motivos.FindAsync(id);
            if (motivo == null) return NotFound();
            _context.Motivos.Remove(motivo);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
