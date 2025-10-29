using Microsoft.EntityFrameworkCore;
using Universidade.Application.Interfaces;
using Universidade.Domain.Entities;
using Universidade.Infrastructure.Persistence;

namespace Universidade.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly UniversityDbContext _ctx;

        public CourseRepository(UniversityDbContext ctx)
        {
            _ctx = ctx;
        }

        /// <summary>
        /// Adiciona uma nova disciplina ao banco de dados.
        /// </summary>
        public async Task AddAsync(Course e, CancellationToken ct = default)
        {
            _ctx.Courses.Add(e);
            await _ctx.SaveChangesAsync(ct);
        }

        /// <summary>
        /// Remove uma disciplina existente.
        /// </summary>
        public async Task DeleteAsync(Course e, CancellationToken ct = default)
        {
            _ctx.Courses.Remove(e);
            await _ctx.SaveChangesAsync(ct);
        }

        /// <summary>
        /// Retorna uma disciplina pelo Id.
        /// </summary>
        public Task<Course?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return _ctx.Courses.FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        /// <summary>
        /// Retorna todas as disciplinas ordenadas por nome.
        /// </summary>
        public async Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken ct = default)
        {
            return await _ctx.Courses
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync(ct);
        }


        /// <summary>
        /// Atualiza os dados de uma disciplina.
        /// </summary>
        public async Task UpdateAsync(Course e, CancellationToken ct = default)
        {
            _ctx.Courses.Update(e);
            await _ctx.SaveChangesAsync(ct);
        }

        /// <summary>
        /// Verifica se já existe uma disciplina com o mesmo código.
        /// </summary>
        public Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
        {
            return _ctx.Courses.AnyAsync(s => s.Code == code, ct);
        }
    }
}
