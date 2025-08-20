using System.ComponentModel.DataAnnotations;

namespace Prueba.Models
{
    public class Alumno
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        public virtual ICollection<AlumnoCurso> AlumnoCursos { get; set; }


    }
}
