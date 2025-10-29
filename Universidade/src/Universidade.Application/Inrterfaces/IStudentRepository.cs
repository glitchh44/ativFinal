using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Universidade.Domain.Entities;

namespace Universidade.Application.Interfaces;

public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Student entity, CancellationToken ct = default);
    Task UpdateAsync(Student entity, CancellationToken ct = default);
    Task DeleteAsync(Student entity, CancellationToken ct = default);
    Task<bool> ExistsByRegistrationAsync(string registrationNumber, CancellationToken ct = default);
}
