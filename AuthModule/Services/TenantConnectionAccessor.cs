namespace AuthModule.Services;

public class TenantConnectionAccessor : ITenantConnectionAccessor
{
    public Guid? TenantId { get; private set; }
    public string TenantIndex { get; private set; }
    public string DataBaseName { get; private set; }
    public bool HasTenant => TenantId.HasValue && !string.IsNullOrWhiteSpace(DataBaseName);

    public void SetTenant(Guid tenantId, string tenantIndex, string dataBaseName)
    {
        TenantId = tenantId;
        TenantIndex = tenantIndex;
        DataBaseName = dataBaseName;
    }

    public void Clear()
    {
        TenantId = null;
        TenantIndex = null;
        DataBaseName = null;
    }
}
