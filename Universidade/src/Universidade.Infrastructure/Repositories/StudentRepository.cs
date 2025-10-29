using Microsoft.EntityFrameworkCore;
using Universidade.Application.Interfaces;
using Universidade.Domain.Entities;
using Universidade.Infrastructure.Persistence;

namespace Universidade.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly UniversityDbContext _ctx;
    public StudentRepository(UniversityDbContext ctx) => _ctx = ctx;

    public async Task AddAsync(Student e, CancellationToken ct = default)
    { _ctx.Students.Add(e); await _ctx.SaveChangesAsync(ct); }

    public async Task DeleteAsync(Student e, CancellationToken ct = default)
    { _ctx.Students.Remove(e); await _ctx.SaveChangesAsync(ct); }

    public Task<Student?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _ctx.Students.FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _ctx.Students
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync(ct); // List<Student>

        return list; // OK: List<Student> -> IReadOnlyList<Student>
    }

    public async Task UpdateAsync(Student e, CancellationToken ct = default)
    { _ctx.Students.Update(e); await _ctx.SaveChangesAsync(ct); }

    public Task<bool> ExistsByRegistrationAsync(string ra, CancellationToken ct = default)
        => _ctx.Students.AnyAsync(s => s.RegistrationNumber == ra, ct);
}
