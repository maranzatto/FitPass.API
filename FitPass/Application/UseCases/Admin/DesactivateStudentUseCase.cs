using FitPass.Application.Interfaces.Repositories.Admin;
using static FitPass.Application.Exceptions.BusinessException;

namespace FitPass.Application.UseCases.Admin
{
    public class DesactivateStudentUseCase
    {
        private readonly IStudentRepository _repository;

        public DesactivateStudentUseCase(IStudentRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task Execute(Guid id)
        {
            var student = await _repository.GetByIdAsync(id)
                ?? throw new StudentNotFoundException();

            student.Deactivate();

            await _repository.UpdateAsync(student);
        }
    }
}
