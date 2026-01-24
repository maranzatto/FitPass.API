using FitPass.Domain.Enums;
using FitPass.Domain.Exceptions.Common;
using FitPass.Domain.Exceptions.User;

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
                throw new InvalidIdException(nameof(User));

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new InvalidUserEmailException();

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new InvalidUserPasswordException();

            if (!Enum.IsDefined(typeof(Roles), role))
                throw new InvalidUserRoleException();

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
                throw new InvalidUserRoleException();

            Role = role;
            Touch();
        }

        public void ChangePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new InvalidUserPasswordException();

            PasswordHash = newPasswordHash;
            Touch();
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new UserAlreadyInactiveException();

            IsActive = false;
            Touch();
        }

        public void Activate()
        {
            if (IsActive)
                throw new UserAlreadyActiveException();

            IsActive = true;
            Touch();
        }

        private void Touch()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
