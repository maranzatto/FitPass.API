namespace FitPass.Application.Exceptions;

public abstract class BusinessException : Exception
{
    protected BusinessException(string message) : base(message) { }

    public sealed class StudentDocumentAlreadyExistsException : BusinessException
    {
        public StudentDocumentAlreadyExistsException()
            : base("Já existe um aluno cadastrado com este documento.")
        {
        }
    }

    public sealed class StudentEmailAlreadyExistsException : BusinessException
    {
        public StudentEmailAlreadyExistsException()
            : base("Email já cadastrado.")
        {
        }
    }

    public sealed class StudentNotFoundException : BusinessException
    {
        public StudentNotFoundException()
            : base("Aluno não encontrado.")
        {
        }
    }

}