using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prueba.Dtos;
using Prueba.Models;

namespace Prueba.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnoCursoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlumnoCursoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/AlumnoCurso
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlumnoCurso>>> Get()
        {
            return await _context.AlumnoCursos
                .Include(ac => ac.Alumno)
                .Include(ac => ac.Curso)
                .ToListAsync();
        }

        // GET: api/AlumnoCurso/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AlumnoCurso>> Get(int id)
        {
            var alumnoCurso = await _context.AlumnoCursos
                .Include(ac => ac.Alumno)
                .Include(ac => ac.Curso)
                .FirstOrDefaultAsync(ac => ac.Id == id);

            if (alumnoCurso == null) return NotFound();
            return alumnoCurso;
        }

        // POST: api/AlumnoCurso
        [HttpPost]
        public async Task<ActionResult<AlumnoCursoDto>> Post(AlumnoCursoDto dto)
        {
            // Verificar si ya existe la relación
            var existeRelacion = await _context.AlumnoCursos
                .AnyAsync(ac => ac.AlumnoId == dto.AlumnoId && ac.CursoId == dto.CursoId);

            if (existeRelacion)
            {
                return Conflict(new { message = "El alumno ya está inscrito en este curso." });
            }

            var alumnoCurso = new AlumnoCurso
            {
                AlumnoId = dto.AlumnoId,
                CursoId = dto.CursoId
            };

            _context.AlumnoCursos.Add(alumnoCurso);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = alumnoCurso.Id }, alumnoCurso);
        }

        // PUT: api/AlumnoCurso/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, AlumnoCurso alumnoCurso)
        {
            if (id != alumnoCurso.Id) return BadRequest();

            _context.Entry(alumnoCurso).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/AlumnoCurso/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var alumnoCurso = await _context.AlumnoCursos.FindAsync(id);
            if (alumnoCurso == null) return NotFound();

            _context.AlumnoCursos.Remove(alumnoCurso);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
