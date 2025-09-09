using Platform.Domain.Common;

namespace Platform.Domain.Exceptions;

public sealed record ConflictFailure(
    string PropertyName,          // API/DTO field name (not DB column)
    string ErrorMessage,
    object? AttemptedValue = null,
    string? ErrorCode = "Conflict.Unique");

public sealed class ConflictException(string aggregate, IEnumerable<ConflictFailure> failures, Exception inner)
    : DomainException("One or more conflicts occurred.", inner)
{
    public string Aggregate { get; } = aggregate;
    public IReadOnlyList<ConflictFailure> Failures { get; } = failures.ToList().AsReadOnly();
}