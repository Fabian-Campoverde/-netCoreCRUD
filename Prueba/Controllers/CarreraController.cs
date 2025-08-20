using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prueba.Dtos;
using Prueba.Models;

namespace Prueba.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarreraController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CarreraController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Carrera>>> GetCarreras()
        {
            return await _context.Carreras.ToListAsync();
        }

        // GET: api/Carrera/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Carrera>> GetCarrera(int id)
        {
            var Carrera = await _context.Carreras.FindAsync(id);

            if (Carrera == null)
            {
                return NotFound();
            }

            return Ok(Carrera);
        }

        // POST: api/Carrera
        [HttpPost]
        public async Task<ActionResult<CarreraDto>> PostCarrera(CarreraDto dto)
        {
            var Carrera = new Carrera
            {
                Nombre = dto.Nombre
            };

            _context.Carreras.Add(Carrera);
            await _context.SaveChangesAsync();

            return Ok(Carrera);
        }

        // PUT: api/Carrera/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCarrera(int id, CarreraDto CarreraDto)
        {
            if (id != CarreraDto.Id)
            {
                return BadRequest();
            }

            var Carrera = await _context.Carreras.FindAsync(id);

            if (Carrera == null)
            {
                return NotFound();
            }

            // Mapear DTO → Entidad
            Carrera.Nombre = CarreraDto.Nombre;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarreraExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok(Carrera);
        }

        // DELETE: api/Carrera/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCarrera(int id)
        {
            var Carrera = await _context.Carreras.FindAsync(id);
            if (Carrera == null)
            {
                return NotFound();
            }

            _context.Carreras.Remove(Carrera);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CarreraExists(int id)
        {
            return _context.Carreras.Any(e => e.Id == id);
        }
    }
}
