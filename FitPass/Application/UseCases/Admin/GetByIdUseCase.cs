using FitPass.Application.DTOs.Admin.Students;
using FitPass.Application.Interfaces.Repositories.Admin;

namespace FitPass.Application.UseCases.Admin
{
    public class GetByIdUseCase
    {
        private readonly IStudentRepository _repository;

        public GetByIdUseCase(IStudentRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<StudentDto> Execute(Guid id)
        {
            var student = await _repository.GetByIdAsync(id);

            if (student is null)
                throw new KeyNotFoundException("Student not found.");

            return new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email ?? string.Empty,
                BirthDate = student.BirthDate,
                Age = student.Age,
                Active = !student.IsDeleted
            };
        }
    }
}
