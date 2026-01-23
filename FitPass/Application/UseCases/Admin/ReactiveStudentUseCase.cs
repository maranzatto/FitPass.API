using FitPass.Application.Interfaces.Repositories.Admin;

namespace FitPass.Application.UseCases.Admin
{
    public class ReactiveStudentUseCase
    {
        private readonly IStudentRepository _repository;

        public ReactiveStudentUseCase(IStudentRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task Execute(Guid id)
        {
            var student = await _repository.GetByIdIncludingDeletedAsync(id);

            student.Reactive();

            await _repository.UpdateAsync(student);
        }
    }

}
