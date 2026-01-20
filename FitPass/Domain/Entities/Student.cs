using FitPass.Domain.Enums;
using System.Net.NetworkInformation;

namespace FitPass.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; private set; }
        public PaymentSituation Status { get; private set; } = PaymentSituation.Pending;
        public int Code { get; private set; }
        public string Name { get; private set; }
        public string Document { get; private set; }
        public int Age { get; private set; }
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

        protected Student()
        {
            Name = null!;
            Document = null!;
            PhoneNumber = null!;
            IsDeleted = false;
        }

        public Student(Guid id, string name, string document, string phoneNumber, PaymentSituation initialStatus = PaymentSituation.Pending)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id inválido.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nome é obrigatório.");

            if (string.IsNullOrWhiteSpace(document))
                throw new ArgumentException("Documento é obrigatório.");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Telefone é obrigatório.");

            Id = id;
            Name = name;
            Document = document;
            PhoneNumber = phoneNumber;
            Status = initialStatus;
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nome inválido.");

            Name = name;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsPaid()
        {
            if (Status == PaymentSituation.Paid)
                throw new InvalidOperationException("Aluno já está com pagamento em dia.");

            if (IsDeleted)
                throw new InvalidOperationException("Aluno está inativo.");

            Status = PaymentSituation.Paid;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            if (IsDeleted)
                throw new InvalidOperationException("Aluno está inativo.");

            IsDeleted = true;
            Status = PaymentSituation.Pending;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Restore()
        {
            if (!IsDeleted)
                throw new InvalidOperationException("Aluno não está inativo.");

            IsDeleted = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
