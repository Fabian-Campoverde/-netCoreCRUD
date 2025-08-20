namespace Prueba.Dtos
{
    public class AlumnoDto
    {
        public int? Id { get; set; }
        public string Nombre { get; set; }
        public List<CursoDto>? Cursos { get; set; }
    }
}
