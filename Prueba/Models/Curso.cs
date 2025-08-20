using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prueba.Models
{
    public class Curso
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Titulo { get; set; }

        [ForeignKey("Carrera")]
        public int? CarreraId { get; set; }
        public virtual Carrera? Carrera { get; set; }

        public ICollection<AlumnoCurso> AlumnoCursos { get; set; }
    }
}
