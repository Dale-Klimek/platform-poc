using Platform.Domain.Common;

namespace Platform.Domain.Extensions;

public static class ModelExtensions
{
    public static void SetDateCreated(this BaseCreatedAuditableEntity model, DateTimeOffset date)
    {
        model.DateCreated = date;
    }

    public static void SetCreatedBy(this BaseCreatedAuditableEntity model, string user)
    {
        model.CreatedBy = user;
    }
    
    public static void SetDateUpdated(this BaseUpdatedAuditableEntity model, DateTimeOffset date)
    {
        model.DateUpdated = date;
    }
    public static void SetUpdatedBy(this BaseUpdatedAuditableEntity model, string user)
    {
        model.UpdatedBy = user;
    }
}