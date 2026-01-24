namespace FitPass.Domain.Exceptions.User;

public sealed class InvalidUserEmailException : DomainException
{
    public InvalidUserEmailException()
        : base("Email do usuário é inválido.")
    {
    }
}

public sealed class InvalidUserPasswordException : DomainException
{
    public InvalidUserPasswordException()
        : base("Senha do usuário é inválida.")
    {
    }
}

public sealed class InvalidUserRoleException : DomainException
{
    public InvalidUserRoleException()
        : base("Role do usuário é inválida.")
    {
    }
}
public sealed class UserAlreadyActiveException : DomainException
{
    public UserAlreadyActiveException()
        : base("Usuário já está ativo.")
    {
    }
}

public sealed class UserAlreadyInactiveException : DomainException
{
    public UserAlreadyInactiveException()
        : base("Usuário já está inativo.")
    {
    }
}