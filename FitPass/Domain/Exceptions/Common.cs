namespace FitPass.Domain.Exceptions.Common;

public sealed class InvalidIdException : DomainException
{
    public InvalidIdException(string entity)
        : base($"Id inválido para {entity}.")
    {
    }
}

public sealed class InvalidEmailException : DomainException
{
    public InvalidEmailException(string entity)
        : base($"Email inválido para {entity}.")
    {
    }
}

public sealed class InvalidBirthDateException : DomainException
{
    public InvalidBirthDateException(string entity)
        : base($"Data de nascimento inválida para {entity}.")
    {
    }
}
