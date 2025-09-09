namespace Platform.Domain.Common;

public abstract class BaseCreatedAuditableEntity : BaseEntity
{
    public DateTimeOffset DateCreated { get; internal set; } = DateTimeOffset.UtcNow;
    public string? CreatedBy { get; internal set; }
}

public abstract class BaseUpdatedAuditableEntity : BaseCreatedAuditableEntity
{
    public DateTimeOffset DateUpdated { get; internal set; } = DateTimeOffset.UtcNow;
    public string? UpdatedBy { get; internal set; }
}