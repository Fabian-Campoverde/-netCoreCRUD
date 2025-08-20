using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prueba.Dtos;
using Prueba.Models;

namespace Prueba.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CursoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Curso>>> GetCursos()
        {
            return await _context.Cursos.ToListAsync();
        }

        // GET: api/Curso/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Curso>> GetCurso(int id)
        {
            var Curso = await _context.Cursos.FindAsync(id);

            if (Curso == null)
            {
                return NotFound();
            }

            return Ok(Curso);
        }

        // POST: api/Curso
        [HttpPost]
        public async Task<ActionResult<CursoDto>> PostCurso(CursoDto dto)
        {

            if(dto == null || string.IsNullOrWhiteSpace(dto.Titulo) || dto.CarreraId <= 0)
            {
                return BadRequest("Datos inválidos para crear el curso.");
            }
            if (!CarreraExists(dto.CarreraId))
            {
                return NotFound();
            }
            var Curso = new Curso
            {
                Titulo = dto.Titulo,
                CarreraId= dto.CarreraId
            };

            _context.Cursos.Add(Curso);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCurso), new { id = Curso.Id }, Curso);
        }

        // PUT: api/Curso/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCurso(int id, CursoDto CursoDto)
        {
            if (id != CursoDto.Id)
            {
                return BadRequest();
            }

            var Curso = await _context.Cursos.FindAsync(id);

            if (Curso == null)
            {
                return NotFound();
            }

            // Mapear DTO → Entidad
            Curso.Titulo = CursoDto.Titulo;
            if (!CarreraExists(CursoDto.CarreraId))
            {
                return NotFound();
            }
            Curso.CarreraId = CursoDto.CarreraId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CursoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok(Curso);
        }

        // DELETE: api/Curso/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCurso(int id)
        {
            var Curso = await _context.Cursos.FindAsync(id);
            if (Curso == null)
            {
                return NotFound();
            }

            _context.Cursos.Remove(Curso);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CursoExists(int id)
        {
            return _context.Cursos.Any(e => e.Id == id);
        }
        private bool CarreraExists(int id)
        {
            return _context.Carreras.Any(e => e.Id == id);
        }


    }
}
