using Universidade.Application.Interfaces;
using Universidade.Application.ViewModels;
using Universidade.Domain.Entities;

namespace Universidade.Application.Services
{
    public class CourseService
    {
        private readonly ICourseRepository _repo;

        public CourseService(ICourseRepository repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Retorna todas as disciplinas (Courses) como ViewModels.
        /// </summary>
        public async Task<IReadOnlyList<CourseVM>> GetAllAsync()
        {
            var courses = await _repo.GetAllAsync();
            return courses.Select(c => new CourseVM
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Credits = c.Credits,
                Department = c.Department
            }).ToList();
        }

        /// <summary>
        /// Retorna uma disciplina específica pelo Id.
        /// </summary>
        public async Task<CourseVM?> GetAsync(Guid id)
        {
            var c = await _repo.GetByIdAsync(id);
            return c is null ? null : new CourseVM
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Credits = c.Credits,
                Department = c.Department
            };
        }

        /// <summary>
        /// Cria uma nova disciplina, verificando se o código já existe.
        /// </summary>
        public async Task CreateAsync(CourseVM vm)
        {
            if (await _repo.ExistsByCodeAsync(vm.Code))
                throw new InvalidOperationException("Já existe disciplina com este código.");

            var entity = new Course(vm.Name, vm.Code, vm.Credits, vm.Department);
            await _repo.AddAsync(entity);
        }

        /// <summary>
        /// Atualiza uma disciplina existente.
        /// </summary>
        public async Task UpdateAsync(CourseVM vm)
        {
            var c = await _repo.GetByIdAsync(vm.Id) ?? throw new KeyNotFoundException("Disciplina não encontrada.");
            c.Update(vm.Name, vm.Code, vm.Credits, vm.Department);
            await _repo.UpdateAsync(c);
        }

        /// <summary>
        /// Exclui uma disciplina pelo Id.
        /// </summary>
        public async Task DeleteAsync(Guid id)
        {
            var c = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Disciplina não encontrada.");
            await _repo.DeleteAsync(c);
        }
    }
}
