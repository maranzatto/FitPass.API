namespace FitPass.Domain.Exceptions.Student;

public sealed class InvalidStudentCodeException : DomainException
{
    public InvalidStudentCodeException()
        : base("Código do aluno é inválido.")
    {
    }
}

public sealed class InvalidStudentNameException : DomainException
{
    public InvalidStudentNameException()
        : base("Nome do aluno é inválido.")
    {
    }
}

public sealed class InvalidStudentDocumentException : DomainException
{
    public InvalidStudentDocumentException()
        : base("Documento do aluno é inválido.")
    {
    }
}

public sealed class InvalidStudentPhoneException : DomainException
{
    public InvalidStudentPhoneException()
        : base("Telefone do aluno é inválido.")
    {
    }
}

public sealed class InvalidStudentGenderException : DomainException
{
    public InvalidStudentGenderException()
        : base("Gênero do aluno é inválido.")
    {
    }
}

public sealed class StudentInactiveException : DomainException
{
    public StudentInactiveException()
        : base("Aluno está inativo.")
    {
    }
}

public sealed class StudentAlreadyInactiveException : DomainException
{
    public StudentAlreadyInactiveException()
        : base("Aluno já está inativo.")
    {
    }
}

public sealed class StudentNotInactiveException : DomainException
{
    public StudentNotInactiveException()
        : base("Aluno não está inativo.")
    {
    }
}

public sealed class StudentAlreadyPaidException : DomainException
{
    public StudentAlreadyPaidException()
        : base("Pagamento já registrado.")
    {
    }
}
