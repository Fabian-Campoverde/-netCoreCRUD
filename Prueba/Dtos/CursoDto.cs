namespace Prueba.Dtos
{
    public class CursoDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; }

        public int? AlumnoCursoId { get; set; }

        public int CarreraId { get; set; }
    }
}
