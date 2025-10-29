using Universidade.Domain.Entities;

namespace Universidade.Application.Interfaces
{
    public interface ICourseRepository
    {
        /// <summary>
        /// Retorna uma disciplina pelo Id.
        /// </summary>
        Task<Course?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Retorna todas as disciplinas.
        /// </summary>
        Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken ct = default);

        /// <summary>
        /// Adiciona uma nova disciplina ao banco de dados.
        /// </summary>
        Task AddAsync(Course entity, CancellationToken ct = default);

        /// <summary>
        /// Atualiza os dados de uma disciplina existente.
        /// </summary>
        Task UpdateAsync(Course entity, CancellationToken ct = default);

        /// <summary>
        /// Remove uma disciplina do banco de dados.
        /// </summary>
        Task DeleteAsync(Course entity, CancellationToken ct = default);

        /// <summary>
        /// Verifica se já existe uma disciplina com o mesmo código.
        /// </summary>
        Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default);
    }
}
