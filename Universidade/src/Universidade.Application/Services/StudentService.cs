using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Universidade.Application.Interfaces;
using Universidade.Application.ViewModels;
using Universidade.Domain.Entities;

namespace Universidade.Application.Services;

public class StudentService
{
    private readonly IStudentRepository _repo;
    public StudentService(IStudentRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<StudentVM>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(s => new StudentVM
        {
            Id = s.Id,
            Name = s.Name,
            RegistrationNumber = s.RegistrationNumber,
            Email = s.Email,
            BirthDate = s.BirthDate
        }).ToList();

    public async Task<StudentVM?> GetAsync(Guid id)
    {
        var s = await _repo.GetByIdAsync(id);
        return s is null ? null : new StudentVM
        {
            Id = s.Id,
            Name = s.Name,
            RegistrationNumber = s.RegistrationNumber,
            Email = s.Email,
            BirthDate = s.BirthDate
        };
    }

    public async Task CreateAsync(StudentVM vm)
    {
        if (await _repo.ExistsByRegistrationAsync(vm.RegistrationNumber))
            throw new InvalidOperationException("Já existe aluno com este RA.");
        await _repo.AddAsync(new Student(vm.Name, vm.RegistrationNumber, vm.Email, vm.BirthDate));
    }

    public async Task UpdateAsync(StudentVM vm)
    {
        var s = await _repo.GetByIdAsync(vm.Id) ?? throw new KeyNotFoundException();
        s.Update(vm.Name, vm.Email, vm.BirthDate);
        await _repo.UpdateAsync(s);
    }

    public async Task DeleteAsync(Guid id)
    {
        var s = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException();
        await _repo.DeleteAsync(s);
    }
}
