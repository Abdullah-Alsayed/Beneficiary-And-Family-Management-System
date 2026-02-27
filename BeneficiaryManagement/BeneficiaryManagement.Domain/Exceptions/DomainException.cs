namespace BeneficiaryManagement.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }

    public DomainException(string message, Exception innerException)
        : base(message, innerException) { }
}

public class DuplicateNationalIdException : DomainException
{
    public DuplicateNationalIdException(string nationalId)
        : base($"A beneficiary with National ID '{nationalId}' already exists.") { }
}

public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with identifier '{key}' was not found.") { }
}
