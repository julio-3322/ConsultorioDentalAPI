using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConsultorioDentalAPI.Data;
using ConsultorioDentalAPI.Models;

namespace ConsultorioDentalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HorariosDentistasController : ControllerBase
    {
        private readonly ConsultorioContext _context;

        public HorariosDentistasController(ConsultorioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HorarioDentista>>> GetHorarios()
        {
            return await _context.HorariosDentistas.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HorarioDentista>> GetHorario(int id)
        {
            var horario = await _context.HorariosDentistas.FindAsync(id);
            if (horario == null) return NotFound();
            return horario;
        }

        [HttpPost]
        public async Task<ActionResult<HorarioDentista>> PostHorario(HorarioDentista horario)
        {
            _context.HorariosDentistas.Add(horario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetHorario), new { id = horario.HorarioID }, horario);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutHorario(int id, HorarioDentista horario)
        {
            if (id != horario.HorarioID) return BadRequest();
            _context.Entry(horario).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHorario(int id)
        {
            var horario = await _context.HorariosDentistas.FindAsync(id);
            if (horario == null) return NotFound();
            _context.HorariosDentistas.Remove(horario);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
