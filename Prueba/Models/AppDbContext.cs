using Microsoft.EntityFrameworkCore;

namespace Prueba.Models
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Carrera> Carreras { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<AlumnoCurso> AlumnoCursos { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Carrera>(entity =>
            {
                entity.ToTable("Carreras");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasMany(e => e.Cursos)
                      .WithOne(c => c.Carrera)
                      .HasForeignKey(c => c.CarreraId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Curso>()
            .HasOne(c => c.Carrera)
            .WithMany(ca => ca.Cursos)
            .HasForeignKey(c => c.CarreraId)
            .OnDelete(DeleteBehavior.Cascade);

            // Relación muchos a muchos
            modelBuilder.Entity<AlumnoCurso>()
                .HasKey(ac => ac.Id);

            modelBuilder.Entity<AlumnoCurso>()
                .HasOne(ac => ac.Alumno)
                .WithMany(a => a.AlumnoCursos)
                .HasForeignKey(ac => ac.AlumnoId);

            modelBuilder.Entity<AlumnoCurso>()
                .HasOne(ac => ac.Curso)
                .WithMany(c => c.AlumnoCursos)
                .HasForeignKey(ac => ac.CursoId);
        }



    }
}
