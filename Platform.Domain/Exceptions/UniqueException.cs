using Platform.Domain.Common;

namespace Platform.Domain.Exceptions;

public sealed class UniqueException(string tableName, IReadOnlyList<string> columns, Exception innerException)
    : DomainException(string.Empty, innerException)
{
    public string TableName { get; } = tableName;
    public IReadOnlyList<string> Columns { get; } = columns;
}