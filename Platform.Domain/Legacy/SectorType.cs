using Platform.Domain.Common;

namespace Platform.Domain.Legacy;

public sealed class SectorType : BaseEntity
{
    public int SectorTypeId { get; private set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    
    public SectorType(string name, bool isActive)
    {
        Name = name;
        IsActive = isActive;
    }
    
    private SectorType()
    {
        // EF Core
    }
}