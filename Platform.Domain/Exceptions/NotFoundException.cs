using Platform.Domain.Common;

namespace Platform.Domain.Exceptions;

public sealed class NotFoundException(string message) : DomainException(message)
{
    public NotFoundException() : this(string.Empty)
    {
        
    }
}