namespace Platform.Domain.Platform;

public sealed class Inbox
{
    public Guid OperationId { get; set; }
    public DateTimeOffset AppliedAt { get; set; }
}