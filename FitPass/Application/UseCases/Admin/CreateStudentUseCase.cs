using FitPass.Application.DTOs.Admin.Students;
using FitPass.Application.Interfaces.Repositories.Admin;
using FitPass.Domain.Entities;
using static FitPass.Application.Exceptions.BusinessException;

namespace FitPass.Application.UseCases.Admin
{
    public class CreateStudentUseCase
    {
        private readonly IStudentRepository _repository;
        private readonly Random _random;

        public CreateStudentUseCase(IStudentRepository repository, Random random)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public async Task<Guid> Execute(CreateStudentCommand command)
        {
            if (await _repository.ExistsByDocumentAsync(command.Document))
                throw new StudentDocumentAlreadyExistsException();

            if (await _repository.ExistsByEmailAsync(command.Email))
                throw new StudentEmailAlreadyExistsException();

            var id = Guid.NewGuid();

            var code = await GenerateCode();

            var student = new Student(
                id,
                code,
                command.Name,
                command.Email,
                command.Document,
                command.PhoneNumber,
                command.BirthDate,
                command.Gender
            );

            await _repository.AddAsync(student);

            return student.Id;
        }

        private async Task<int> GenerateCode()
        {
            int code;

            do
            {
                code = _random.Next(100000, 1_000_000);
            }
            while (await _repository.ExistsByCodeAsync(code));

            return code;
        }
    }
}
