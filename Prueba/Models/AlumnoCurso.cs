using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prueba.Models
{
    public class AlumnoCurso
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Alumno")]
        public int AlumnoId { get; set; }
        public virtual  Alumno Alumno { get; set; }

        [ForeignKey("Curso")]
        public int CursoId { get; set; }
        public virtual Curso Curso { get; set; }
    }
}
