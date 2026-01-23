using FitPass.Domain.Entities;

namespace FitPass.Application.Interfaces.Repositories.Admin
{
    public interface IStudentRepository
    {
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DesactivateStudentAsync(Guid id);
        Task ReactiveStudentAsync(Guid id);
        Task<Student> GetByIdAsync(Guid id);
        Task<Student> GetByIdIncludingDeletedAsync(Guid id);
        Task<IReadOnlyList<Student>> GetAllAsync();
        Task<bool> ExistsByCodeAsync(int code);
        Task<bool> ExistsByDocumentAsync(string document);
        Task<bool> ExistsByEmailAsync(string email);
    }
}
