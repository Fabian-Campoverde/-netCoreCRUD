using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prueba.Dtos;
using Prueba.Models;

namespace Prueba.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlumnoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlumnoDto>>> GetAlumnos()
        {
            return await _context.Alumnos
                .Select(a => new AlumnoDto
                {
                    Id = a.Id,
                    Nombre = a.Nombre,
                    Cursos = a.AlumnoCursos.Select(ac => new CursoDto
                    {
                        Id = ac.Curso.Id,
                        Titulo = ac.Curso.Titulo,
                        AlumnoCursoId = ac.Id
                    }).ToList()
                })
                .ToListAsync();
        }

        // GET: api/Alumno/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Alumno>> GetAlumno(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);

            if (alumno == null)
            {
                return NotFound();
            }

            return Ok(alumno);
        }

        // POST: api/Alumno
        [HttpPost]
        public async Task<ActionResult<AlumnoDto>> PostAlumno(AlumnoDto dto)
        {
            var alumno = new Alumno
            {
                Nombre = dto.Nombre
            };

            _context.Alumnos.Add(alumno);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAlumno), new { id = alumno.Id }, alumno);
        }

        // PUT: api/Alumno/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAlumno(int id, AlumnoDto alumnoDto)
        {
            if (id != alumnoDto.Id)
            {
                return BadRequest();
            }

            var alumno = await _context.Alumnos.FindAsync(id);

            if (alumno == null)
            {
                return NotFound();
            }

            // Mapear DTO → Entidad
            alumno.Nombre = alumnoDto.Nombre;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AlumnoExists(id))
                {
                    return NotFound(new { message = "El alumno no fue encontrado." });
                }
                else
                {
                    throw;
                }
            }

            return Ok(alumno); // mejor devolver la entidad actualizada
        }

        // DELETE: api/Alumno/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlumno(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno == null)
            {
                return NotFound();
            }

            _context.Alumnos.Remove(alumno);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AlumnoExists(int id)
        {
            return _context.Alumnos.Any(e => e.Id == id);
        }
    }
}

