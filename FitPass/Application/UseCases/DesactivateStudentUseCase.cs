using FitPass.Application.DTOs.Students;
using FitPass.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FitPass.Application.UseCases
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
                ?? throw new Exception("Proposta não encontrada.");

            student.Deactivate();

            await _repository.UpdateAsync(student);
        }
    }
}
