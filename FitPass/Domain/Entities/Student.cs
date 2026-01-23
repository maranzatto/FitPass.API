using FitPass.Domain.Enums;
using System.Reflection;

namespace FitPass.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; private set; }
        public PaymentSituation Status { get; private set; } = PaymentSituation.Pending;
        public int Code { get; private set; }
        public string Name { get; private set; }
        public string Document { get; private set; }
        public DateTime BirthDate { get; private set; }
        public string? Email { get; private set; }
        public string PhoneNumber { get; private set; }
        public Gender Gender { get; private set; }
        public string? Address { get; private set; }
        public string? City { get; private set; }
        public string? State { get; private set; }
        public string? ZipCode { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public bool IsDeleted { get; private set; } = false;
        public int Age =>
            DateTime.UtcNow.Year - BirthDate.Year -
            (DateTime.UtcNow.DayOfYear < BirthDate.DayOfYear ? 1 : 0);

        protected Student()
        {
            Name = null!;
            Document = null!;
            PhoneNumber = null!;
            IsDeleted = false;
        }

        public Student(
           Guid id,
           int code,
           string name,
           string email,
           string document,
           string phoneNumber,
           DateTime birthDate,
           Gender gender,
           PaymentSituation initialStatus = PaymentSituation.Pending)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id inválido.");

            if (code < 100000 || code > 999999)
                throw new ArgumentException("Code inválido.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nome é obrigatório.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email é obrigatório.");

            if (!email.Contains("@"))
                throw new ArgumentException("Email inválido.");

            if (string.IsNullOrWhiteSpace(document))
                throw new ArgumentException("Documento é obrigatório.");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Telefone é obrigatório.");

            if (!Enum.IsDefined(typeof(Gender), gender))
                throw new ArgumentException("Gênero inválido.");

            if (birthDate >= DateTime.UtcNow)
                throw new ArgumentException("Data de nascimento inválida.");

            Id = id;
            Code = code;
            Name = name;
            Email = email;
            Document = document;
            PhoneNumber = phoneNumber;
            BirthDate = birthDate;
            Gender = gender;
            Status = initialStatus;

            IsDeleted = false;
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nome inválido.");

            Name = name;
            Touch();
        }

        public void ChangeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email inválido.");

            Email = email;
            UpdatedAt = DateTime.UtcNow;
            Touch();
        }

        public void UpdateAddress(
            string? address,
            string? city,
            string? state,
            string? zipCode)
        {
            Address = address;
            City = city;
            State = state;
            ZipCode = zipCode;
            Touch();
        }

        public void MarkAsPaid()
        {
            if (IsDeleted)
                throw new InvalidOperationException("Aluno inativo.");

            if (Status == PaymentSituation.Paid)
                throw new InvalidOperationException("Pagamento já registrado.");

            Status = PaymentSituation.Paid;
            Touch();
        }

        public void Deactivate()
        {
            if (IsDeleted)
                throw new InvalidOperationException("Aluno já está inativo.");

            IsDeleted = true;
            Touch();
        }

        public void Reactive()
        {
            if (!IsDeleted)
                throw new InvalidOperationException("Aluno não está inativo.");

            IsDeleted = false;
            Touch();
        }

        private void Touch()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
