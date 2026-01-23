using FitPass.Domain.Enums;

namespace FitPass.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public Roles Role { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        protected User()
        {
            Email = null!;
            PasswordHash = null!;
        }

        public User(
            Guid id,
            string email,
            string passwordHash,
            Roles role)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id inválido.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email é obrigatório.");

            if (!email.Contains("@"))
                throw new ArgumentException("Email inválido.");

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Senha inválida.");

            if (!Enum.IsDefined(typeof(Roles), role))
                throw new ArgumentException("Role inválida.");

            Id = id;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            IsActive = true;
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeRole(Roles role)
        {
            if (!Enum.IsDefined(typeof(Roles), role))
                throw new ArgumentException("Role inválida.");

            Role = role;
            Touch();
        }

        public void ChangePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new ArgumentException("Senha inválida.");

            PasswordHash = newPasswordHash;
            Touch();
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new InvalidOperationException("Usuário já está inativo.");

            IsActive = false;
            Touch();
        }

        public void Activate()
        {
            if (IsActive)
                throw new InvalidOperationException("Usuário já está ativo.");

            IsActive = true;
            Touch();
        }

        private void Touch()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
