using Microsoft.EntityFrameworkCore;
using Universidade.Domain.Entities; // IMPORTANTE: precisa desse using para Course/Student

namespace Universidade.Infrastructure.Persistence
{
    public class UniversityDbContext : DbContext
    {
        public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>(); // <-- ADICIONE ESTA LINHA

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Student (mantenha/ajuste conforme já tinha)
            modelBuilder.Entity<Student>(b =>
            {
                b.Property(p => p.Name).HasMaxLength(120).IsRequired();
                b.Property(p => p.RegistrationNumber).HasMaxLength(20).IsRequired();
                b.Property(p => p.Email).HasMaxLength(256).IsRequired();
                b.HasIndex(p => p.RegistrationNumber).IsUnique();
            });

            // Course (NOVO)
            modelBuilder.Entity<Course>(b =>
            {
                b.Property(p => p.Name).HasMaxLength(120).IsRequired();
                b.Property(p => p.Code).HasMaxLength(20).IsRequired();
                b.Property(p => p.Department).HasMaxLength(80).IsRequired();
                b.HasIndex(p => p.Code).IsUnique(); // Código único
            });
        }
    }
}
