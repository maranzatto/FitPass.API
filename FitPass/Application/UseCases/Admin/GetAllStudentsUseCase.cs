using FitPass.Application.DTOs.Admin.Students;
using FitPass.Application.Interfaces.Repositories.Admin;

namespace FitPass.Application.UseCases.Admin
{
    public class GetAllStudentsUseCase
    {
        private readonly IStudentRepository _repository;

        public GetAllStudentsUseCase(IStudentRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<IReadOnlyList<StudentDto>> Execute()
        {
            var students = await _repository.GetAllAsync();

            return students.Select(student => new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email ?? "N/D",
                BirthDate = student.BirthDate,
                Age = student.Age,
                Active = !student.IsDeleted
            }).ToList();
        }
    }
}
